# Runs every case in its own app, at UTC and en-US, and takes a picture of the screen
# usage: run.ps1 -Exe <DatePickerRepro.exe> -Output <folder>
param([string]$Exe, [string]$Output)

$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force $Output | Out-Null
$Output = (Resolve-Path $Output).Path
$Exe = (Resolve-Path $Exe).Path
Add-Type -AssemblyName System.Drawing, System.Windows.Forms

function Save-Screen($name) {
    try {
        $bounds = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
        $bitmap = [System.Drawing.Bitmap]::new($bounds.Width, $bounds.Height)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        $graphics.CopyFromScreen(0, 0, 0, 0, $bitmap.Size)
        $bitmap.Save("$Output/$name.png", [System.Drawing.Imaging.ImageFormat]::Png)
        $graphics.Dispose()
        $bitmap.Dispose()
    }
    catch { Write-Host "No picture for $name`: $_" }
}

function Invoke-Case($case) {
    $log = "$Output/$case.log"
    Set-Content $log $null
    $env:REPRO_CASE = $case
    $env:REPRO_LOG = $log
    $process = Start-Process $Exe -PassThru
    $handle = $process.Handle # without it, ExitCode stays empty
    $pictured = $false
    $deadline = (Get-Date).AddSeconds(90)
    while (-not $process.HasExited -and (Get-Date) -lt $deadline) {
        if (-not $pictured -and (Select-String -Path $log -Pattern ' PICTURE$' -Quiet)) {
            Start-Sleep 1
            Save-Screen $case
            $pictured = $true
        }
        Start-Sleep -Milliseconds 200
    }
    if (-not $process.HasExited) {
        Save-Screen "$case-timeout"
        Stop-Process -Id $process.Id -Force
        Add-Content $log "REPRO $case TIMEOUT"
    }
    $process.WaitForExit()
    Add-Content $log ('REPRO {0} EXIT 0x{1:X8}' -f $case, $process.ExitCode)
    Get-Content $log | Write-Host
}

$originalTimeZone = tzutil /g
$originalCulture = (Get-Culture).Name
try {
    tzutil /s 'UTC'
    Set-Culture 'en-US'
    foreach ($case in '1900', '1920', '1950', '1900-workaround', '1920-workaround') {
        Invoke-Case $case
    }
}
finally {
    tzutil /s $originalTimeZone
    Set-Culture $originalCulture
    Remove-Item Env:REPRO_CASE, Env:REPRO_LOG -ErrorAction SilentlyContinue
}
