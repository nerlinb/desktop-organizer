@echo off
REM Desktop Organizer - Build Script
REM Tự động tìm MSBuild và build project

echo ========================================
echo Desktop Organizer - Build Script
echo ========================================
echo.

REM Tìm MSBuild
echo [1/4] Đang tìm MSBuild...

set MSBUILD_PATH=

REM Thử Visual Studio 2022
if exist "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH=C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe
    goto :found
)

if exist "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH=C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe
    goto :found
)

if exist "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH=C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe
    goto :found
)

REM Thử Visual Studio 2019
if exist "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH=C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe
    goto :found
)

REM Không tìm thấy
echo [ERROR] Không tìm thấy MSBuild!
echo.
echo Vui lòng cài đặt Visual Studio 2022:
echo https://visualstudio.microsoft.com/downloads/
echo.
echo Hoặc mở project trong Visual Studio và build bằng Ctrl+Shift+B
pause
exit /b 1

:found
echo [OK] Tìm thấy MSBuild: %MSBUILD_PATH%
echo.

REM Restore NuGet packages
echo [2/4] Đang restore NuGet packages...
nuget restore DesktopOrganizer.csproj
if errorlevel 1 (
    echo [WARNING] NuGet restore failed. Tiếp tục build...
)
echo.

REM Clean
echo [3/4] Đang clean project...
"%MSBUILD_PATH%" DesktopOrganizer.csproj /t:Clean /p:Configuration=Release /v:minimal
echo.

REM Build
echo [4/4] Đang build project...
"%MSBUILD_PATH%" DesktopOrganizer.csproj /p:Configuration=Release /p:Platform="Any CPU" /v:minimal

if errorlevel 1 (
    echo.
    echo ========================================
    echo [ERROR] Build FAILED!
    echo ========================================
    pause
    exit /b 1
)

echo.
echo ========================================
echo [SUCCESS] Build COMPLETED!
echo ========================================
echo.
echo Output: bin\Release\DesktopOrganizer.exe
echo.
echo Để chạy app:
echo   1. Double-click: bin\Release\DesktopOrganizer.exe
echo   2. Hoặc run: start bin\Release\DesktopOrganizer.exe
echo.

REM Hỏi có muốn chạy ngay không
set /p RUN="Bạn có muốn chạy app ngay không? (Y/N): "
if /i "%RUN%"=="Y" (
    echo.
    echo Đang khởi động Desktop Organizer...
    start bin\Release\DesktopOrganizer.exe
)

pause
