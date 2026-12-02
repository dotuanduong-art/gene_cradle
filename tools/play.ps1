# Opens the project in Unity (if it is not open yet), loads Boot.unity and enters Play Mode. Started by Play.bat.
$ErrorActionPreference = 'Continue' # PS 5.1 turns the CLI's stderr into terminating errors; exit codes are checked instead
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
function Stop-Play([string]$message) { Write-Host $message -ForegroundColor Red; Read-Host 'Enter de dong'; exit 1 }
function Get-State {
    $status = (& unity status --project-path $root --format json 2>$null) -join "`n" | ConvertFrom-Json
    return @($status.data.instances | Select-Object -ExpandProperty state -First 1)
}

if (-not (Get-Command unity -ErrorAction SilentlyContinue)) { Stop-Play "Khong tim thay Unity CLI ('unity') trong PATH." }

# An open Editor holds Temp/UnityLockfile exclusively (same check as run-tests.ps1).
$lock = Join-Path $root 'Temp/UnityLockfile'
$editorOpen = $false
if (Test-Path $lock) { try { [IO.File]::Open($lock, 'Open', 'ReadWrite', 'None').Close() } catch { $editorOpen = $true } }

if (-not $editorOpen) {
    $version = (Select-String -Path (Join-Path $root 'ProjectSettings/ProjectVersion.txt') -Pattern '^m_EditorVersion:\s*(\S+)').Matches[0].Groups[1].Value
    $unity = Join-Path $env:ProgramFiles "Unity\Hub\Editor\$version\Editor\Unity.exe"
    if (-not (Test-Path $unity)) { Stop-Play "Khong tim thay Unity $version tai $unity." }
    Write-Host "Dang mo Unity $version (lan dau co the mat vai phut)..."
    Start-Process $unity -ArgumentList "-projectPath `"$root`""
}

Write-Host 'Cho Unity san sang...'
$deadline = (Get-Date).AddMinutes(10)
while ((Get-State) -ne 'ready') {
    if ((Get-Date) -gt $deadline) { Stop-Play 'Unity chua san sang sau 10 phut. Xem cua so Unity co loi hay hop thoai khong.' }
    Start-Sleep -Seconds 3
}

$playing = & unity command script eval 'return UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode;' --project-path $root --result-only 2>$null
if ($playing -eq 'true') { Write-Host 'Unity dang o Play Mode roi.'; exit 0 }

# Never discard the user's unsaved edits: opening Boot would ask to save them.
$scenes = (& unity command scene list_open --project-path $root --result-only 2>$null) -join "`n" | ConvertFrom-Json
$dirty = @($scenes | Where-Object { $_.isDirty } | ForEach-Object { $_.path })
if ($dirty.Count -gt 0) { Stop-Play "Scene chua luu: $($dirty -join ', '). Luu (Ctrl+S) roi chay lai." }

$script = Join-Path $env:TEMP 'gene_play.cs'
Set-Content -Encoding utf8 $script @'
const string boot = "Assets/_Project/Scenes/Boot.unity";
if (UnityEngine.SceneManagement.SceneManager.sceneCount > 1 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != boot)
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(boot, UnityEditor.SceneManagement.OpenSceneMode.Single);
UnityEditor.EditorApplication.EnterPlaymode();
return "ok";
'@
& unity command script eval --file $script --project-path $root 2>$null | Out-Null
if ($LASTEXITCODE -ne 0) { Stop-Play 'Khong vao duoc Play Mode. Xem Console trong Unity.' }

# Bring Unity to the front so the Game view gets the keyboard.
$editor = Get-Process Unity -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
if ($editor) { (New-Object -ComObject WScript.Shell).AppActivate($editor.Id) | Out-Null }
Write-Host 'Vao game roi. Choi moi: Choi moi -> chon khe. Thoat: bam nut Play tren Unity.'
