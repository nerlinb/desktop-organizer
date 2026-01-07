# Desktop Organizer - Build Script (PowerShell)
# Tự động tìm MSBuild và build project

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Desktop Organizer - Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# [1/4] Tìm MSBuild
Write-Host "[1/4] Đang tìm MSBuild..." -ForegroundColor Yellow

$msbuildPaths = @(
    "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe"
)

$msbuild = $null
foreach ($path in $msbuildPaths) {
    if (Test-Path $path) {
        $msbuild = $path
        break
    }
}

if (-not $msbuild) {
    Write-Host "[ERROR] Không tìm thấy MSBuild!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Vui lòng cài đặt Visual Studio 2022:" -ForegroundColor Yellow
    Write-Host "https://visualstudio.microsoft.com/downloads/" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Hoặc mở project trong Visual Studio và build bằng Ctrl+Shift+B" -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "[OK] Tìm thấy MSBuild: $msbuild" -ForegroundColor Green
Write-Host ""

# [2/4] Restore NuGet packages
Write-Host "[2/4] Đang restore NuGet packages..." -ForegroundColor Yellow
try {
    nuget restore DesktopOrganizer.csproj 2>&1 | Out-Null
    Write-Host "[OK] NuGet restore completed" -ForegroundColor Green
} catch {
    Write-Host "[WARNING] NuGet restore failed. Tiếp tục build..." -ForegroundColor Yellow
}
Write-Host ""

# [3/4] Clean
Write-Host "[3/4] Đang clean project..." -ForegroundColor Yellow
& $msbuild DesktopOrganizer.csproj /t:Clean /p:Configuration=Release /v:minimal
Write-Host ""

# [4/4] Build
Write-Host "[4/4] Đang build project..." -ForegroundColor Yellow
& $msbuild DesktopOrganizer.csproj /p:Configuration=Release /p:Platform="Any CPU" /v:minimal

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "[ERROR] Build FAILED!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "[SUCCESS] Build COMPLETED!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Output: bin\Release\DesktopOrganizer.exe" -ForegroundColor Cyan
Write-Host ""
Write-Host "Để chạy app:" -ForegroundColor Yellow
Write-Host "  1. Double-click: bin\Release\DesktopOrganizer.exe"
Write-Host "  2. Hoặc run: .\bin\Release\DesktopOrganizer.exe"
Write-Host ""

# Hỏi có muốn chạy ngay không
$run = Read-Host "Bạn có muốn chạy app ngay không? (Y/N)"
if ($run -eq "Y" -or $run -eq "y") {
    Write-Host ""
    Write-Host "Đang khởi động Desktop Organizer..." -ForegroundColor Green
    Start-Process "bin\Release\DesktopOrganizer.exe"
}

Read-Host "Press Enter to exit"
