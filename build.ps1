param(
    [switch]$Run
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$distDir = Join-Path $root "dist"

if (-not (Test-Path $distDir)) {
    New-Item -ItemType Directory -Path $distDir | Out-Null
}

$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    throw "C# Compiler (csc.exe) not found at $csc"
}

$outExe = Join-Path $distDir "GhostScreenGuard.exe"
$sources = @(
    (Join-Path $root "src\Program.cs"),
    (Join-Path $root "src\GuardConfig.cs"),
    (Join-Path $root "src\SettingsForm.cs")
)

Write-Host "==> Compiling GhostScreenGuard..." -ForegroundColor Cyan
& $csc /nologo /optimize+ /target:winexe /out:$outExe /r:System.Windows.Forms.dll /r:System.Drawing.dll $sources

if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE"
}

Write-Host "==> Successfully built: $outExe" -ForegroundColor Green

if ($Run) {
    Start-Process -FilePath $outExe
}
