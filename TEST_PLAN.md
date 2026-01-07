# Desktop Organizer - Test Plan

## 🧪 Test Checklist

### ✅ **Phase 1: Build & Launch**

#### 1.1 Build Test
- [ ] Open `DesktopOrganizer.csproj` in Visual Studio
- [ ] Build succeeds without errors
- [ ] No warnings (hoặc chỉ có warnings không quan trọng)
- [ ] File `bin\Release\DesktopOrganizer.exe` được tạo
- [ ] File `System.Data.SQLite.dll` có trong `bin\Release\`

#### 1.2 Launch Test
- [ ] Double-click `DesktopOrganizer.exe`
- [ ] MainWindow hiển thị đúng kích thước (1200×700)
- [ ] Search bar hiển thị ở trên cùng
- [ ] Toolbar có 3 nút: Quét Desktop, Tổ chức, Hoàn tác
- [ ] Status label hiển thị "Sẵn sàng"
- [ ] Không có error dialogs

---

### ✅ **Phase 2: File Scanning**

#### 2.1 Scan Desktop
**Steps**:
1. Click nút "🔍 Quét Desktop"
2. Đợi vài giây

**Expected Results**:
- [ ] Status label thay đổi: "Đang quét Desktop..."
- [ ] Sau vài giây: "Đã quét X files"
- [ ] Boxes xuất hiện cho mỗi category có files
- [ ] Mỗi box hiển thị:
  - [ ] Tên category (Documents, Images, etc.)
  - [ ] Màu sắc riêng biệt
  - [ ] Badge số lượng file (góc phải header)
  - [ ] Rounded corners
  - [ ] Shadow effect

#### 2.2 Empty Categories
**Expected**:
- [ ] Categories không có files KHÔNG hiển thị boxes
- [ ] Hoặc hiển thị với FileCount = 0

#### 2.3 Large File Count
**Test với 100+ files**:
- [ ] Scan hoàn tất trong < 5 giây
- [ ] UI không freeze
- [ ] Memory usage < 50MB (check Task Manager)

---

### ✅ **Phase 3: Search Functionality**

#### 3.1 Basic Search
**Steps**:
1. Gõ "test" vào search bar
2. Đợi 150ms (debounce)

**Expected**:
- [ ] Clear button (X) xuất hiện
- [ ] Result label hiển thị "X / Total files"
- [ ] Boxes có files match: opacity = 1.0 (normal)
- [ ] Boxes không có files match: opacity = 0.4 (mờ)
- [ ] File count trong badge cập nhật

#### 3.2 Case-Insensitive Search
**Test**:
- [ ] Gõ "TEST" → tìm thấy "test.txt"
- [ ] Gõ "TeSt" → tìm thấy "test.txt"

#### 3.3 Empty Search
**Steps**:
1. Clear search (click X)

**Expected**:
- [ ] Tất cả boxes hiển thị lại (opacity = 1.0)
- [ ] File count trở về số ban đầu
- [ ] Result label: "Total files"

#### 3.4 No Results
**Steps**:
1. Gõ "xyzabc123notfound"

**Expected**:
- [ ] Result label màu đỏ: "0 / Total files"
- [ ] Tất cả boxes bị mờ (opacity = 0.4)

#### 3.5 Performance
**Test với 1000+ files**:
- [ ] Search response < 100ms
- [ ] Không lag khi gõ liên tục
- [ ] Debounce hoạt động (chỉ search sau khi ngừng gõ)

---

### ✅ **Phase 4: Box Interactions**

#### 4.1 Dragging
**Steps**:
1. Click và giữ header của box
2. Kéo box đến vị trí khác

**Expected**:
- [ ] Cursor thay đổi thành SizeAll (4 mũi tên)
- [ ] Box di chuyển mượt mà (60 FPS)
- [ ] Không có flickering
- [ ] Không có lag (ngay cả với 100+ files)

#### 4.2 Resizing
**Steps**:
1. Hover chuột vào góc dưới phải của box
2. Cursor thay đổi thành SizeNWSE
3. Click và kéo để resize

**Expected**:
- [ ] Box resize mượt mà
- [ ] Không resize nhỏ hơn MinimumSize (150×40)
- [ ] Content scale đúng
- [ ] Rounded corners vẫn đẹp

#### 4.3 Collapse/Expand
**Steps**:
1. Double-click vào header của box

**Expected**:
- [ ] Box collapse xuống chỉ còn header (40px)
- [ ] Double-click lại → expand về kích thước cũ
- [ ] Animation mượt mà

#### 4.4 Visual Quality
**Check**:
- [ ] Rounded corners mượt (không răng cưa)
- [ ] Gradient header đẹp
- [ ] Shadow effect hiển thị
- [ ] Text rõ ràng (ClearType)
- [ ] Badge circle hoàn hảo

---

### ✅ **Phase 5: File Organization**

#### 5.1 Organize Files
**Steps**:
1. Click nút "📁 Tổ chức"
2. Click "Yes" trong confirmation dialog
3. Đợi progress

**Expected**:
- [ ] Confirmation dialog xuất hiện
- [ ] Status label: "Đang tổ chức files..."
- [ ] Progress: "Đang xử lý: X%"
- [ ] Completion dialog: "Đã tổ chức X files thành công!"
- [ ] Thư mục mới xuất hiện trên Desktop:
  - [ ] Documents/
  - [ ] Images/
  - [ ] Videos/
  - [ ] (các category khác)
- [ ] Files được di chuyển vào đúng thư mục

#### 5.2 File Conflicts
**Test**:
1. Tạo file trùng tên trong thư mục đích
2. Organize lại

**Expected**:
- [ ] File mới được đổi tên: "filename (1).ext"
- [ ] Không overwrite file cũ
- [ ] Không có error

#### 5.3 Locked Files
**Test**:
1. Mở một file (để lock)
2. Organize

**Expected**:
- [ ] Failed files được báo cáo
- [ ] Dialog hiển thị: "X files thất bại"
- [ ] App không crash

#### 5.4 Performance
**Test với 100+ files**:
- [ ] Organization hoàn tất trong < 10 giây
- [ ] Progress bar cập nhật smooth
- [ ] UI không freeze

---

### ✅ **Phase 6: Undo System**

#### 6.1 Basic Undo
**Steps**:
1. Organize files
2. Click nút "↶ Hoàn tác"

**Expected**:
- [ ] Files được di chuyển về Desktop
- [ ] Vị trí gốc được restore
- [ ] Success dialog: "Đã hoàn tác thành công!"
- [ ] Desktop quét lại tự động

#### 6.2 Multiple Undo
**Steps**:
1. Organize → Undo
2. Organize → Undo
3. Organize → Undo

**Expected**:
- [ ] Mỗi lần undo đúng thao tác gần nhất
- [ ] SQLite database track đúng

#### 6.3 No Undo Available
**Steps**:
1. Click Undo khi chưa organize

**Expected**:
- [ ] Dialog: "Không có thao tác nào để hoàn tác"
- [ ] Không có error

#### 6.4 Database Persistence
**Steps**:
1. Organize files
2. Đóng app
3. Mở lại app
4. Click Undo

**Expected**:
- [ ] Undo vẫn hoạt động (data persisted)
- [ ] Database file tồn tại: `%AppData%\DesktopOrganizer\undo.db`

---

### ✅ **Phase 7: Notes Widget**

#### 7.1 Show Notes
**Steps**:
1. Press Ctrl+Shift+N

**Expected**:
- [ ] Notes widget xuất hiện (250×300)
- [ ] Floating window (TopMost)
- [ ] Header: "📝 Quick Notes"
- [ ] Minimize button (−)
- [ ] Close button (✕)

#### 7.2 Type Notes
**Steps**:
1. Gõ text vào notes
2. Đợi 10 giây

**Expected**:
- [ ] Text được lưu tự động
- [ ] File tồn tại: `%AppData%\DesktopOrganizer\Data\notes.txt`
- [ ] Nội dung đúng
- [ ] UI không freeze khi save

#### 7.3 Minimize to Tray
**Steps**:
1. Click minimize button (−)

**Expected**:
- [ ] Widget ẩn
- [ ] Icon xuất hiện trong system tray
- [ ] Balloon tip hiển thị (lần đầu)

#### 7.4 Restore from Tray
**Steps**:
1. Double-click tray icon

**Expected**:
- [ ] Widget hiển thị lại
- [ ] Text vẫn còn
- [ ] Tray icon biến mất

#### 7.5 Hotkey Toggle
**Steps**:
1. Press Ctrl+Shift+N (widget visible)
2. Press Ctrl+Shift+N (widget hidden)

**Expected**:
- [ ] Toggle show/hide hoạt động
- [ ] Hotkey hoạt động từ bất kỳ app nào

#### 7.6 Persistence
**Steps**:
1. Gõ text
2. Đóng widget
3. Mở lại (Ctrl+Shift+N)

**Expected**:
- [ ] Text được restore
- [ ] Không mất data

#### 7.7 Performance
**Check**:
- [ ] Memory < 10MB (Task Manager)
- [ ] Save operation < 50ms
- [ ] UI responsive

---

### ✅ **Phase 8: Performance Testing**

#### 8.1 FPS Test (Dragging)
**Steps**:
1. Kéo box liên tục trong 10 giây
2. Quan sát smoothness

**Expected**:
- [ ] 60 FPS (smooth, no stuttering)
- [ ] Cursor không lag
- [ ] Box di chuyển mượt mà

**Debug** (optional):
```csharp
// Add to BoxControl.cs OnPaint
Debug.WriteLine($"FPS: {_frameCount}");
```

#### 8.2 Memory Test
**Steps**:
1. Mở Task Manager
2. Scan 100+ files
3. Kéo thả boxes nhiều lần
4. Search nhiều lần
5. Observe memory

**Expected**:
- [ ] Initial: ~10MB
- [ ] After scan: ~20-30MB
- [ ] After operations: < 50MB
- [ ] No memory leaks (không tăng liên tục)

#### 8.3 CPU Test
**Steps**:
1. Mở Task Manager
2. Perform operations
3. Observe CPU

**Expected**:
- [ ] Idle: < 1% CPU
- [ ] Scanning: < 10% CPU
- [ ] Dragging: < 5% CPU
- [ ] Organizing: 10-20% CPU (temporary)

#### 8.4 Startup Time
**Test**:
- [ ] App khởi động trong < 2 giây
- [ ] UI responsive ngay lập tức

---

### ✅ **Phase 9: Error Handling**

#### 9.1 Access Denied
**Test**:
1. Tạo file read-only
2. Organize

**Expected**:
- [ ] File bị skip
- [ ] Báo cáo trong failed files
- [ ] App không crash

#### 9.2 Disk Full
**Test** (nếu có thể):
- [ ] Graceful error message
- [ ] Không mất data

#### 9.3 Invalid Path
**Test**:
- [ ] App handle được edge cases
- [ ] Không crash

---

### ✅ **Phase 10: UI/UX Testing**

#### 10.1 Visual Consistency
**Check**:
- [ ] Fonts consistent (Segoe UI)
- [ ] Colors harmonious
- [ ] Spacing uniform
- [ ] Alignment correct

#### 10.2 Responsiveness
**Test**:
- [ ] Resize MainWindow → boxes re-layout
- [ ] Minimum size respected
- [ ] No UI elements cut off

#### 10.3 Tooltips (if any)
**Check**:
- [ ] Tooltips hiển thị đúng
- [ ] Text rõ ràng

#### 10.4 Keyboard Navigation
**Test**:
- [ ] Tab key navigation
- [ ] Enter/Escape keys
- [ ] Hotkeys hoạt động

---

## 📊 Test Results Template

```
=== DESKTOP ORGANIZER TEST RESULTS ===
Date: _______________
Tester: _______________
Build: Release / Debug

PHASE 1: Build & Launch          [ PASS / FAIL ]
PHASE 2: File Scanning            [ PASS / FAIL ]
PHASE 3: Search Functionality     [ PASS / FAIL ]
PHASE 4: Box Interactions         [ PASS / FAIL ]
PHASE 5: File Organization        [ PASS / FAIL ]
PHASE 6: Undo System              [ PASS / FAIL ]
PHASE 7: Notes Widget             [ PASS / FAIL ]
PHASE 8: Performance Testing      [ PASS / FAIL ]
PHASE 9: Error Handling           [ PASS / FAIL ]
PHASE 10: UI/UX Testing           [ PASS / FAIL ]

OVERALL: [ PASS / FAIL ]

Notes:
_________________________________
_________________________________
_________________________________
```

---

## 🐛 Bug Report Template

```
BUG REPORT
----------
Title: _______________
Severity: [ Critical / High / Medium / Low ]
Phase: _______________

Steps to Reproduce:
1. _______________
2. _______________
3. _______________

Expected Result:
_______________

Actual Result:
_______________

Screenshots/Logs:
_______________

Environment:
- OS: Windows ___
- .NET: 4.8
- Build: Release/Debug
```

---

## ✅ Quick Test (5 minutes)

Nếu không có thời gian test đầy đủ:

1. [ ] Build thành công
2. [ ] App khởi động
3. [ ] Click "Quét Desktop" → boxes xuất hiện
4. [ ] Gõ search → filtering hoạt động
5. [ ] Kéo box → mượt mà (60 FPS)
6. [ ] Click "Tổ chức" → files di chuyển
7. [ ] Click "Hoàn tác" → files restore
8. [ ] Ctrl+Shift+N → notes widget hiện
9. [ ] Đóng app → không crash

**Nếu tất cả PASS → App hoạt động tốt!** ✅

---

**Good luck testing!** 🚀
