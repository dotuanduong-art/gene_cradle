<#
.SYNOPSIS
    Runs Unity EditMode/PlayMode tests headless and prints a summary.
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File tools/run-tests.ps1 -Platform All
.NOTES
    Exit code: 0 = all tests passed; 1 = failed test, compile error, Editor open, or Unity not found.
    Results: Logs/tests/<platform>-<yyyyMMdd-HHmmss>.xml (+ .log next to it).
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

# An open Editor holds Temp/UnityLockfile exclusively; a leftover file from a closed Editor can be opened.
$lock = Join-Path $root 'Temp/UnityLockfile'
if (Test-Path $lock) {
    try { [IO.File]::Open($lock, 'Open', 'ReadWrite', 'None').Close() }
    catch {
        Write-Host "Unity Editor has this project open ($lock is locked). Close the Editor, then run again." -ForegroundColor Red
        exit 1
    }
}

$outDir = Join-Path $root 'Logs/tests'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$platforms = if ($Platform -eq 'All') { 'EditMode', 'PlayMode' } else { , $Platform }
$failed = $false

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
