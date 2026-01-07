# Hướng Dẫn Cài Build Tools & Build Project

## 📥 Bước 1: Download Build Tools for Visual Studio 2022

### **Link Download**:
```
https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022
```

### **Hoặc Direct Link**:
```
https://aka.ms/vs/17/release/vs_BuildTools.exe
```

---

## 🔧 Bước 2: Cài Đặt Build Tools

### **2.1 Chạy Installer**
1. Double-click file `vs_BuildTools.exe` đã download
2. Đợi Visual Studio Installer mở

### **2.2 Chọn Workload**
Trong Visual Studio Installer:

1. Tab **"Workloads"**
2. Tìm và tick: **".NET desktop build tools"**
3. Bên phải sẽ hiển thị components:
   - ✅ .NET Framework 4.8 targeting pack
   - ✅ .NET Framework 4.8 SDK
   - ✅ MSBuild
   - ✅ NuGet package manager

### **2.3 Install**
1. Click nút **"Install"** (góc dưới bên phải)
2. Đợi download & install (15-30 phút)
3. **Kích thước**: ~2-3GB

### **2.4 Hoàn tất**
- Khi xong, có thể đóng installer
- **KHÔNG CẦN** restart máy

---

## 🚀 Bước 3: Build Desktop Organizer

Sau khi cài Build Tools xong:

### **Option A: Dùng Build Script** ⭐ Recommended

```powershell
# Mở PowerShell trong thư mục project
cd "d:\Ca Nhan\Data\desktop-organizer"

# Chạy build script
.\build.bat
```

Script sẽ:
1. Tự động tìm MSBuild
2. Restore NuGet packages (SQLite)
3. Clean project
4. Build Release version
5. Hỏi có muốn chạy app không

### **Option B: Build Thủ Công**

```powershell
# 1. Mở Developer Command Prompt
# Tìm trong Start Menu: "Developer Command Prompt for VS 2022"

# 2. Navigate to project
cd "d:\Ca Nhan\Data\desktop-organizer"

# 3. Restore packages
nuget restore DesktopOrganizer.csproj

# 4. Build
msbuild DesktopOrganizer.csproj /p:Configuration=Release /p:Platform="Any CPU"

# 5. Run
.\bin\Release\DesktopOrganizer.exe
```

---

## ✅ Kiểm Tra Build Thành Công

### **1. Check Output**
Sau khi build, bạn sẽ thấy:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### **2. Check File**
File được tạo:
```
d:\Ca Nhan\Data\desktop-organizer\bin\Release\DesktopOrganizer.exe
```

Size: ~2MB

### **3. Check Dependencies**
Trong thư mục `bin\Release\`:
- ✅ `DesktopOrganizer.exe`
- ✅ `System.Data.SQLite.dll`
- ✅ Thư mục `x86\` và `x64\`

---

## 🐛 Troubleshooting

### **Lỗi: "MSBuild not found"**

**Nguyên nhân**: Build Tools chưa cài đúng

**Giải pháp**:
1. Mở lại Visual Studio Installer
2. Click "Modify"
3. Đảm bảo ".NET desktop build tools" được tick
4. Click "Modify" để cài lại

### **Lỗi: "NuGet not found"**

**Giải pháp**:
```powershell
# Download nuget.exe
Invoke-WebRequest -Uri https://dist.nuget.org/win-x86-commandline/latest/nuget.exe -OutFile nuget.exe

# Restore packages
.\nuget.exe restore DesktopOrganizer.csproj
```

### **Lỗi: "SQLite.dll not found" khi chạy**

**Giải pháp**:
1. Mở thư mục: `packages\System.Data.SQLite.Core.1.0.118.0\build\net48\`
2. Copy thư mục `x86\` và `x64\` vào `bin\Release\`

---

## 📋 Quick Checklist

```
[ ] Download Build Tools
[ ] Cài đặt với ".NET desktop build tools"
[ ] Đợi cài đặt hoàn tất
[ ] Chạy build.bat
[ ] Build thành công
[ ] File .exe được tạo
[ ] Chạy app thành công
```

---

## 🎯 Sau Khi Build Xong

### **Chạy App**:
```powershell
.\bin\Release\DesktopOrganizer.exe
```

### **Test App**:
1. Click "🔍 Quét Desktop"
2. Xem boxes xuất hiện
3. Thử search
4. Thử kéo thả boxes
5. Click "📁 Tổ chức" để organize files

### **Test Notes Widget**:
```
Press: Ctrl+Shift+N
```

---

## 💡 Tips

### **Build Nhanh Hơn**
Sau lần đầu, build sẽ nhanh hơn vì:
- Packages đã được restore
- Incremental build

### **Clean Build**
Nếu muốn build lại từ đầu:
```powershell
msbuild DesktopOrganizer.csproj /t:Clean
msbuild DesktopOrganizer.csproj /p:Configuration=Release
```

### **Debug Build**
Nếu cần debug:
```powershell
msbuild DesktopOrganizer.csproj /p:Configuration=Debug
```

---

## 📞 Cần Giúp?

Nếu gặp vấn đề:
1. Check error message
2. Xem phần Troubleshooting ở trên
3. Đảm bảo Build Tools đã cài đúng workload

---

**Bắt đầu từ Bước 1: Download Build Tools!** 🚀

Link: https://aka.ms/vs/17/release/vs_BuildTools.exe
