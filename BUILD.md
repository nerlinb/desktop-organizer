# Hướng dẫn Build Desktop Organizer

## Yêu cầu

- Visual Studio 2019/2022 (Community Edition miễn phí)
- .NET Framework 4.8 SDK

## Cách 1: Build với Visual Studio (Khuyến nghị)

1. **Mở project trong Visual Studio**
   - Click đúp vào file `DesktopOrganizer.csproj`
   - Hoặc: File → Open → Project/Solution → chọn `DesktopOrganizer.csproj`

2. **Restore NuGet Packages**
   - Visual Studio sẽ tự động restore packages
   - Hoặc: Tools → NuGet Package Manager → Restore NuGet Packages

3. **Build Project**
   - Chọn **Release** configuration (thay vì Debug)
   - Build → Build Solution (hoặc Ctrl+Shift+B)
   - File .exe sẽ được tạo tại: `bin\Release\DesktopOrganizer.exe`

## Cách 2: Build với MSBuild (Command Line)

### Bước 1: Mở Developer Command Prompt

- Tìm "Developer Command Prompt for VS 2022" trong Start Menu
- Hoặc: "Developer PowerShell for VS 2022"

### Bước 2: Navigate đến thư mục project

```powershell
cd "d:\Ca Nhan\Data\desktop-organizer"
```

### Bước 3: Restore packages (nếu cần)

```powershell
nuget restore DesktopOrganizer.csproj
```

### Bước 4: Build project

```powershell
msbuild DesktopOrganizer.csproj /p:Configuration=Release /p:Platform="Any CPU"
```

## Cách 3: Build không cần Visual Studio

Nếu bạn không có Visual Studio, có thể tải **Build Tools for Visual Studio**:

1. Tải từ: https://visualstudio.microsoft.com/downloads/
2. Chọn "Build Tools for Visual Studio 2022"
3. Cài đặt với workload: ".NET desktop build tools"
4. Sau đó dùng Developer Command Prompt như Cách 2

## Kiểm tra kết quả

Sau khi build thành công, file executable sẽ ở:
```
bin\Release\DesktopOrganizer.exe
```

Cùng với các file:
- `System.Data.SQLite.dll` (SQLite library)
- `SQLite.Interop.dll` (Native SQLite)

## Chạy ứng dụng

```powershell
.\bin\Release\DesktopOrganizer.exe
```

## Troubleshooting

### Lỗi: "System.Data.SQLite.dll not found"

Đảm bảo file DLL được copy vào thư mục output:
- Kiểm tra `packages\System.Data.SQLite.Core.1.0.118.0\lib\net48\`
- Copy `System.Data.SQLite.dll` vào `bin\Release\`

### Lỗi: "SQLite.Interop.dll not found"

Copy thư mục `x86` và `x64` từ packages vào `bin\Release\`:
- `packages\System.Data.SQLite.Core.1.0.118.0\build\net48\x86\`
- `packages\System.Data.SQLite.Core.1.0.118.0\build\net48\x64\`

## Tạo file EXE standalone

Để tạo file .exe độc lập không cần cài đặt:

1. Build project ở chế độ Release
2. Copy toàn bộ thư mục `bin\Release\` ra nơi khác
3. Đổi tên thư mục thành `DesktopOrganizer`
4. Chạy `DesktopOrganizer.exe`

Hoặc dùng ILMerge để merge tất cả DLL vào 1 file EXE duy nhất.
