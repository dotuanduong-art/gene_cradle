<#
.SYNOPSIS
    Runs Unity EditMode/PlayMode tests and prints a summary.
    Editor open on this project: runs inside it via the Unity CLI (`unity recompile`, `unity command test run`).
    Editor closed: runs a headless Editor.
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File tools/run-tests.ps1 -Platform All
.NOTES
    Exit code: 0 = all tests passed; 1 = failed test, compile error, Editor in Play Mode / not ready /
    unsaved scenes, or Unity not found.
    Results: Logs/tests/<platform>-<yyyyMMdd-HHmmss>.xml (+ .log) headless, .json with a live Editor.
#>
param(
    [ValidateSet('EditMode', 'PlayMode', 'All')]
    [string]$Platform = 'All'
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path

# Unity version comes from the project, so the script follows the locked version (D36).
$version = (Select-String -Path (Join-Path $root 'ProjectSettings/ProjectVersion.txt') -Pattern '^m_EditorVersion:\s*(\S+)').Matches[0].Groups[1].Value
$hubDirs = @(Join-Path $env:ProgramFiles 'Unity\Hub\Editor')
$secondary = Join-Path $env:APPDATA 'UnityHub\secondaryInstallPath.json'
if (Test-Path $secondary) {
    $dir = (Get-Content $secondary -Raw | ConvertFrom-Json)
    if ($dir) { $hubDirs += $dir }
}
$unity = $hubDirs | ForEach-Object { Join-Path $_ "$version\Editor\Unity.exe" } | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $unity) {
    Write-Host "Unity $version not found in: $($hubDirs -join ', '). Install it via Unity Hub." -ForegroundColor Red
    exit 1
}

$outDir = Join-Path $root 'Logs/tests'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$platforms = if ($Platform -eq 'All') { 'EditMode', 'PlayMode' } else { , $Platform }
$failed = $false

# An open Editor holds Temp/UnityLockfile exclusively; a leftover file from a closed Editor can be opened.
$lock = Join-Path $root 'Temp/UnityLockfile'
$editorOpen = $false
if (Test-Path $lock) {
    try { [IO.File]::Open($lock, 'Open', 'ReadWrite', 'None').Close() } catch { $editorOpen = $true }
}

if ($editorOpen) {
    # Editor open: run the tests inside it through the Unity CLI + Pipeline package, never a second headless Editor.
    $ErrorActionPreference = 'Continue' # PS 5.1 turns the CLI's stderr into terminating errors; exit codes are checked instead
    function Invoke-Editor([string[]]$cliArgs) {
        $out = & unity @cliArgs --project-path $root --caller plugin --skill run-tests --result-only 2>$null
        if ($LASTEXITCODE -ne 0) { throw "unity $($cliArgs -join ' ') failed (exit $LASTEXITCODE): $out" }
        return ($out -join "`n") | ConvertFrom-Json
    }
    function Stop-Run([string]$message) { Write-Host $message -ForegroundColor Red; exit 1 }

    if (-not (Get-Command unity -ErrorAction SilentlyContinue)) {
        Stop-Run "Unity Editor has this project open, but the Unity CLI ('unity') is not on PATH. Install it or close the Editor."
    }
    $status = (& unity status --project-path $root --format json 2>$null) -join "`n" | ConvertFrom-Json
    $state = @($status.data.instances | Select-Object -ExpandProperty state -First 1)
    if ($state -ne 'ready') {
        Stop-Run "Unity Editor has this project open but is not ready for commands (state: $state). Wait for import/compile or fix Safe Mode errors, then run again."
    }
    if ((Invoke-Editor 'command', 'script', 'eval', 'return UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode;') -eq $true) {
        Stop-Run 'Unity Editor is in Play Mode. Exit Play Mode yourself, then run again (this script never leaves Play Mode for you).'
    }
    $scenes = Invoke-Editor 'command', 'scene', 'list_open' # assigned first: PS 5.1 pipes a JSON array as one object
    $dirty = @($scenes | Where-Object { $_.isDirty } | ForEach-Object { $_.path })
    if ($dirty.Count -gt 0) { Stop-Run "Unsaved scenes (the test runner would block on a save dialog): $($dirty -join ', '). Save them, then run again." }

    Write-Host "== Recompile (live Editor) ..."
    $compile = (& unity recompile --project-path $root --format json 2>$null) -join "`n" | ConvertFrom-Json
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Compile failed (unity recompile exit $LASTEXITCODE):" -ForegroundColor Red
        $compile.data.errors | ForEach-Object { Write-Host "  $($_.file)($($_.line),$($_.column)): $($_.code) $($_.message)" -ForegroundColor Red }
        if (-not $compile.data.errors) { $compile.errors | ForEach-Object { Write-Host "  $($_.message)" -ForegroundColor Red } }
        exit 1
    }
    # recompile returns before the domain reload ends; the Pipeline server is down until then.
    & unity status --until-ready --project-path $root --format json 2>$null | Out-Null

    foreach ($p in $platforms) {
        $mode = if ($p -eq 'EditMode') { 'editor' } else { 'playmode' }
        $json = Join-Path $outDir "$p-$(Get-Date -Format 'yyyyMMdd-HHmmss').json"
        Write-Host "== $p (live Editor) ..."
        Invoke-Editor 'command', 'test', 'run', '--mode', $mode, '--async-tests', 'true' | Out-Null
        $deadline = (Get-Date).AddMinutes(15)
        do {
            Start-Sleep -Seconds 2
            # Not Invoke-Editor: with failed tests `test status` exits non-zero but still prints the result (CLI >= 1.1.0).
            $result = (& unity command test status --detail failures --project-path $root --format json 2>$null) -join "`n" | ConvertFrom-Json
            if ((Get-Date) -gt $deadline) {
                Stop-Run "${p}: no result after 15 min. If the Editor window is minimized, restore it; see CLAUDE.md 'Lệnh'."
            }
        } while ($result.status -eq 'running')
        $result | ConvertTo-Json -Depth 10 | Set-Content -Encoding utf8 $json

        $sum = $result.summary
        if ($result.status -ne 'completed' -or -not $sum) {
            $failed = $true
            Write-Host "${p}: run did not complete (status: $($result.status)). Unity CLI 1.1.0+ is required: unity self-update." -ForegroundColor Red
            continue
        }
        $color = if ([int]$sum.failed -gt 0) { 'Red' } else { 'Green' }
        Write-Host ("{0}: {1} passed, {2} failed, {3} skipped (total {4}). Results: {5}" -f $p, $sum.passed, $sum.failed, $sum.skipped, $sum.total, $json) -ForegroundColor $color
        foreach ($t in @($result.results | Where-Object { $_.status -eq 'Failed' })) {
            $message = ("$($t.message)" -split "`n" | Where-Object { $_.Trim() } | ForEach-Object { $_.Trim() }) -join ' | '
            Write-Host "  FAILED $($t.fullName): $message" -ForegroundColor Red
        }
        if ([int]$sum.failed -gt 0) { $failed = $true }
    }
    if ($failed) { exit 1 }
    exit 0
}

foreach ($p in $platforms) {
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $xml = Join-Path $outDir "$p-$stamp.xml"
    $log = Join-Path $outDir "$p-$stamp.log"
    Write-Host "== $p (Unity $version) ..."
    # Unity.exe is a GUI-subsystem app: Start-Process -Wait is needed to wait for it and get the exit code.
    $proc = Start-Process -FilePath $unity -Wait -PassThru -NoNewWindow -ArgumentList @(
        '-batchmode', '-projectPath', "`"$root`"", '-runTests', '-testPlatform', $p,
        '-testResults', "`"$xml`"", '-logFile', "`"$log`"")

    $compileErrors = @(Select-String -Path $log -Pattern 'error CS\d+' -ErrorAction SilentlyContinue |
        ForEach-Object { $_.Line.Trim() } | Sort-Object -Unique)
    if ($compileErrors.Count -gt 0 -or -not (Test-Path $xml)) {
        Write-Host "${p}: no test results (Unity exit code $($proc.ExitCode)). Log: $log" -ForegroundColor Red
        $compileErrors | ForEach-Object { Write-Host "  $_" -ForegroundColor Red }
        $failed = $true
        continue
    }

    $run = ([xml](Get-Content $xml -Raw)).'test-run'
    $color = if ([int]$run.failed -gt 0) { 'Red' } else { 'Green' }
    Write-Host ("{0}: {1} passed, {2} failed, {3} skipped (total {4}). Results: {5}" -f $p, $run.passed, $run.failed, $run.skipped, $run.total, $xml) -ForegroundColor $color
    foreach ($case in $run.SelectNodes('//test-case[@result="Failed"]')) {
        $message = ("$($case.failure.message.'#cdata-section')" -split "`n" | Where-Object { $_.Trim() } | Select-Object -First 1)
        Write-Host "  FAILED $($case.fullname): $($message.Trim())" -ForegroundColor Red
    }
    if ([int]$run.failed -gt 0) { $failed = $true }
}

if ($failed) { exit 1 }
exit 0
