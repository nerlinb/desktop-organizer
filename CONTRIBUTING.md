# Contributing to Desktop Organizer

Cảm ơn bạn quan tâm đến việc đóng góp cho Desktop Organizer! 🎉

## 🤝 Cách Đóng Góp

### **1. Report Bugs**

Nếu bạn tìm thấy bug:

1. Kiểm tra [Issues](../../issues) xem bug đã được report chưa
2. Nếu chưa, tạo issue mới với:
   - **Title**: Mô tả ngắn gọn bug
   - **Description**: 
     - Steps to reproduce
     - Expected behavior
     - Actual behavior
     - Screenshots (nếu có)
     - Environment (OS, .NET version)

### **2. Suggest Features**

Có ý tưởng tính năng mới?

1. Tạo issue với label `enhancement`
2. Mô tả:
   - Tính năng là gì
   - Tại sao cần tính năng này
   - Cách implement (nếu có ý tưởng)

### **3. Submit Pull Requests**

#### **Quy Trình**:

1. **Fork** repository
2. **Clone** fork về máy:
   ```bash
   git clone https://github.com/YOUR_USERNAME/desktop-organizer.git
   ```
3. **Create branch** mới:
   ```bash
   git checkout -b feature/your-feature-name
   ```
4. **Make changes** và commit:
   ```bash
   git add .
   git commit -m "Add: your feature description"
   ```
5. **Push** to your fork:
   ```bash
   git push origin feature/your-feature-name
   ```
6. **Create Pull Request** trên GitHub

#### **Commit Message Format**:

```
Type: Short description

Detailed description (optional)

- Change 1
- Change 2
```

**Types**:
- `Add:` - Thêm tính năng mới
- `Fix:` - Sửa bug
- `Update:` - Cập nhật code hiện có
- `Refactor:` - Refactor code
- `Docs:` - Cập nhật documentation
- `Test:` - Thêm/sửa tests
- `Perf:` - Performance improvements

**Example**:
```
Add: Dark mode theme support

Implemented dark mode with toggle button in settings.

- Added ThemeManager class
- Updated all UI components
- Added theme persistence
```

---

## 📋 Code Guidelines

### **C# Coding Style**

1. **Naming Conventions**:
   - Classes: `PascalCase` (e.g., `FileManager`)
   - Methods: `PascalCase` (e.g., `ScanDesktopAsync`)
   - Private fields: `_camelCase` (e.g., `_fileCount`)
   - Constants: `UPPER_CASE` (e.g., `HEADER_HEIGHT`)

2. **Comments**:
   - Inline comments in **Vietnamese**
   - XML documentation in **English**
   - Explain "WHY", not "WHAT"

3. **Performance**:
   - Use `async/await` for I/O operations
   - Dispose GDI objects properly
   - Cache expensive computations
   - Document time complexity for algorithms

4. **Error Handling**:
   - Use try-catch for expected errors
   - Log errors, don't swallow them
   - Provide user-friendly error messages

### **Example Code**:

```csharp
/// <summary>
/// Scans the desktop for files asynchronously
/// </summary>
/// <returns>List of FileInfo objects</returns>
public async Task<List<FileInfo>> ScanDesktopAsync()
{
    // TẠI SAO async: Tránh block UI thread khi scan nhiều files
    return await Task.Run(() =>
    {
        try
        {
            // Implementation
        }
        catch (UnauthorizedAccessException ex)
        {
            // Handle permission errors
            Console.WriteLine($"Access denied: {ex.Message}");
            return new List<FileInfo>();
        }
    });
}
```

---

## 🧪 Testing

### **Before Submitting PR**:

1. **Build** project:
   ```bash
   msbuild DesktopOrganizer.csproj /p:Configuration=Release
   ```

2. **Test** manually:
   - Run app
   - Test your changes
   - Test existing features (regression)

3. **Check** performance:
   - No memory leaks
   - No UI freezing
   - Smooth 60 FPS

4. **Review** code:
   - Remove debug code
   - Remove unused imports
   - Format code properly

---

## 📁 Project Structure

```
desktop-organizer/
├── Core/           # Business logic
├── Data/           # Data models
├── UI/             # User interface
├── Widgets/        # Standalone widgets
└── Properties/     # Assembly info
```

### **Adding New Features**:

1. **Core logic** → `Core/`
2. **UI components** → `UI/`
3. **Widgets** → `Widgets/`
4. **Data models** → `Data/`

---

## 🎯 Priority Areas

Chúng tôi đặc biệt hoan nghênh contributions cho:

### **High Priority**:
- 🐛 Bug fixes
- ⚡ Performance improvements
- 📖 Documentation improvements
- 🧪 Test coverage

### **Medium Priority**:
- ✨ New features (discuss in issue first)
- 🎨 UI/UX improvements
- 🌐 Internationalization (i18n)

### **Low Priority**:
- 🔧 Code refactoring
- 📝 Code comments

---

## 🚫 What NOT to Do

- ❌ Submit PRs without testing
- ❌ Change code style without reason
- ❌ Add dependencies without discussion
- ❌ Break existing functionality
- ❌ Ignore code review feedback

---

## 📞 Questions?

- **Issues**: [GitHub Issues](../../issues)
- **Discussions**: [GitHub Discussions](../../discussions)
- **Email**: (add your email if needed)

---

## 🙏 Thank You!

Every contribution helps make Desktop Organizer better!

**Contributors**:
- [Your Name] - Initial work

See [Contributors](../../graphs/contributors) for full list.

---

**Happy Coding!** 🚀
