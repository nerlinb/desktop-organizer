# Hướng Dẫn Chạy Desktop Organizer

## 🚀 Cách 1: Sử dụng Visual Studio (Khuyến nghị)

### Bước 1: Mở Project
1. Click đúp vào file `DesktopOrganizer.csproj`
2. Hoặc: Mở Visual Studio → File → Open → Project/Solution → chọn `DesktopOrganizer.csproj`

### Bước 2: Restore NuGet Packages
Visual Studio sẽ tự động restore packages (SQLite).

Nếu không tự động:
- Tools → NuGet Package Manager → Restore NuGet Packages

### Bước 3: Build
- Chọn **Release** configuration (thay vì Debug)
- Build → Build Solution (hoặc Ctrl+Shift+B)

### Bước 4: Run
- Debug → Start Without Debugging (Ctrl+F5)
- Hoặc chạy file: `bin\Release\DesktopOrganizer.exe`

---

## 🛠️ Cách 2: Sử dụng Developer Command Prompt

### Bước 1: Mở Developer Command Prompt
Tìm trong Start Menu:
- "Developer Command Prompt for VS 2022"
- Hoặc "Developer PowerShell for VS 2022"

### Bước 2: Navigate đến thư mục
```powershell
cd "d:\Ca Nhan\Data\desktop-organizer"
```

### Bước 3: Restore packages
```powershell
nuget restore DesktopOrganizer.csproj
```

### Bước 4: Build
```powershell
msbuild DesktopOrganizer.csproj /p:Configuration=Release /p:Platform="Any CPU"
```

### Bước 5: Run
```powershell
.\bin\Release\DesktopOrganizer.exe
```

---

## ⚠️ Troubleshooting

### Lỗi: "SQLite.dll not found"

**Giải pháp**:
1. Kiểm tra thư mục `packages\System.Data.SQLite.Core.1.0.118.0\lib\net48\`
2. Copy `System.Data.SQLite.dll` vào `bin\Release\`
3. Copy thư mục `x86\` và `x64\` từ `packages\...\build\net48\` vào `bin\Release\`

### Lỗi: "Access Denied" khi quét Desktop

**Giải pháp**:
- Chạy app với quyền Administrator
- Right-click → Run as Administrator

### Lỗi: "MSBuild not found"

**Giải pháp**:
- Cài đặt Visual Studio 2022 (Community Edition - miễn phí)
- Hoặc cài "Build Tools for Visual Studio 2022"
- Download: https://visualstudio.microsoft.com/downloads/

---

## 📦 Nếu bạn chưa có Visual Studio

### Download Visual Studio 2022 Community (Miễn phí)
1. Truy cập: https://visualstudio.microsoft.com/downloads/
2. Download "Visual Studio 2022 Community"
3. Khi cài đặt, chọn workload: ".NET desktop development"
4. Sau khi cài xong, mở project và build như Cách 1

---

## 🎯 Sau khi chạy thành công

Bạn sẽ thấy:
1. **MainWindow** với search bar ở trên
2. **Toolbar** với 3 nút: Quét Desktop, Tổ chức, Hoàn tác
3. Click **"🔍 Quét Desktop"** để bắt đầu!

### Tính năng có thể test:
- ✅ Quét Desktop và hiển thị boxes
- ✅ Search files (gõ vào search bar)
- ✅ Kéo thả boxes
- ✅ Resize boxes
- ✅ Tổ chức files vào thư mục
- ✅ Undo operations
- ✅ Notes widget (Ctrl+Shift+N)

---

## 💡 Tips

### Chạy nhanh từ Visual Studio
- Press **F5** để run với debugger
- Press **Ctrl+F5** để run không debugger (nhanh hơn)

### Test Performance
Thêm code này vào `BoxControl.cs` để xem FPS:
```csharp
private int _frameCount = 0;
private DateTime _lastFpsCheck = DateTime.Now;

protected override void OnPaint(PaintEventArgs e)
{
    _frameCount++;
    if ((DateTime.Now - _lastFpsCheck).TotalSeconds >= 1)
    {
        Debug.WriteLine($"FPS: {_frameCount}");
        _frameCount = 0;
        _lastFpsCheck = DateTime.Now;
    }
    // ... rest of code
}
```

Xem output trong Visual Studio → View → Output → Debug

---

**Bạn có Visual Studio chưa?** Nếu chưa, tôi khuyên bạn cài Visual Studio 2022 Community (miễn phí) để dễ dàng build và run project này.
