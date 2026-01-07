using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DesktopOrganizer.Widgets
{
    /// <summary>
    /// Widget ghi chú nổi với auto-save, system tray và hotkey
    /// Memory usage: < 10MB
    /// Save operation: < 50ms
    /// </summary>
    public class NotesWidget : Form
    {
        #region Private Fields

        private RichTextBox _notesTextBox;
        private Panel _headerPanel;
        private Label _titleLabel;
        private Button _minimizeButton;
        private Button _closeButton;
        private NotifyIcon _trayIcon;
        private Timer _autoSaveTimer;
        private BackgroundWorker _saveWorker;

        private string _notesFilePath;
        private bool _isDragging = false;
        private Point _dragStartPoint;
        private Point _dragStartLocation;

        // TẠI SAO dùng flag: Tránh save nhiều lần khi text không thay đổi
        private bool _hasUnsavedChanges = false;

        private const int AUTO_SAVE_INTERVAL_MS = 10000; // 10 seconds
        private const int WIDGET_WIDTH = 250;
        private const int WIDGET_HEIGHT = 300;
        private const int HEADER_HEIGHT = 35;

        #endregion

        #region Constructor

        public NotesWidget()
        {
            InitializeNotesPath();
            InitializeComponents();
            InitializeAutoSave();
            InitializeSystemTray();
            RegisterHotkey();
            LoadNotes();
        }

        #endregion

        #region Initialization

        /// <summary>
        /// Khởi tạo đường dẫn file notes
        /// </summary>
        private void InitializeNotesPath()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DesktopOrganizer",
                "Data"
            );

            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }

            _notesFilePath = Path.Combine(appDataPath, "notes.txt");
        }

        /// <summary>
        /// Khởi tạo UI components
        /// </summary>
        private void InitializeComponents()
        {
            // Form settings
            this.Text = "Quick Notes";
            this.Size = new Size(WIDGET_WIDTH, WIDGET_HEIGHT);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(
                Screen.PrimaryScreen.WorkingArea.Right - WIDGET_WIDTH - 20,
                Screen.PrimaryScreen.WorkingArea.Bottom - WIDGET_HEIGHT - 20
            );
            this.TopMost = true; // Luôn ở trên cùng
            this.ShowInTaskbar = false; // Không hiện trong taskbar
            this.BackColor = Color.White;

            // TẠI SAO dùng DoubleBuffered: Giảm flickering khi resize/drag
            this.DoubleBuffered = true;

            // Header panel
            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = HEADER_HEIGHT,
                BackColor = Color.FromArgb(52, 152, 219),
                Cursor = Cursors.SizeAll
            };
            _headerPanel.MouseDown += Header_MouseDown;
            _headerPanel.MouseMove += Header_MouseMove;
            _headerPanel.MouseUp += Header_MouseUp;

            // Title label
            _titleLabel = new Label
            {
                Text = "📝 Quick Notes",
                Location = new Point(10, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            _headerPanel.Controls.Add(_titleLabel);

            // Close button
            _closeButton = new Button
            {
                Text = "✕",
                Location = new Point(WIDGET_WIDTH - 30, 5),
                Size = new Size(25, 25),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _closeButton.FlatAppearance.BorderSize = 0;
            _closeButton.Click += CloseButton_Click;
            _headerPanel.Controls.Add(_closeButton);

            // Minimize button
            _minimizeButton = new Button
            {
                Text = "−",
                Location = new Point(WIDGET_WIDTH - 60, 5),
                Size = new Size(25, 25),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _minimizeButton.FlatAppearance.BorderSize = 0;
            _minimizeButton.Click += MinimizeButton_Click;
            _headerPanel.Controls.Add(_minimizeButton);

            // Notes TextBox
            _notesTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(10),
                BackColor = Color.FromArgb(250, 250, 250),
                ForeColor = Color.FromArgb(50, 50, 50)
            };
            _notesTextBox.TextChanged += NotesTextBox_TextChanged;

            // Add controls
            this.Controls.Add(_notesTextBox);
            this.Controls.Add(_headerPanel);

            // Border
            this.Paint += (s, e) =>
            {
                using (Pen borderPen = new Pen(Color.FromArgb(200, 200, 200), 1))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
                }
            };
        }

        /// <summary>
        /// Khởi tạo auto-save timer
        /// TẠI SAO 10 seconds: Balance giữa data safety và performance
        /// </summary>
        private void InitializeAutoSave()
        {
            _autoSaveTimer = new Timer
            {
                Interval = AUTO_SAVE_INTERVAL_MS
            };
            _autoSaveTimer.Tick += AutoSaveTimer_Tick;
            _autoSaveTimer.Start();

            // TẠI SAO dùng BackgroundWorker: File I/O không block UI thread
            // Save operation phải < 50ms để tránh UI freeze
            _saveWorker = new BackgroundWorker();
            _saveWorker.DoWork += SaveWorker_DoWork;
            _saveWorker.RunWorkerCompleted += SaveWorker_Completed;
        }

        /// <summary>
        /// Khởi tạo system tray icon
        /// </summary>
        private void InitializeSystemTray()
        {
            _trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Information, // TODO: Thay bằng custom icon
                Text = "Quick Notes - Desktop Organizer",
                Visible = false
            };

            // Context menu cho tray icon
            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Show Notes", null, (s, e) => ShowWidget());
            contextMenu.Items.Add("Exit", null, (s, e) => Application.Exit());
            _trayIcon.ContextMenuStrip = contextMenu;

            // Double-click để show
            _trayIcon.DoubleClick += (s, e) => ShowWidget();
        }

        #endregion

        #region Hotkey Registration

        // Windows API cho global hotkey
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int HOTKEY_ID = 1;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint VK_N = 0x4E; // 'N' key

        /// <summary>
        /// Đăng ký hotkey Ctrl+Shift+N
        /// </summary>
        private void RegisterHotkey()
        {
            // TẠI SAO dùng global hotkey: User có thể show/hide từ bất kỳ đâu
            RegisterHotKey(this.Handle, HOTKEY_ID, MOD_CONTROL | MOD_SHIFT, VK_N);
        }

        /// <summary>
        /// Xử lý Windows messages cho hotkey
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;

            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                // Toggle show/hide
                if (this.Visible)
                    HideWidget();
                else
                    ShowWidget();
            }

            base.WndProc(ref m);
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Xử lý khi text thay đổi
        /// </summary>
        private void NotesTextBox_TextChanged(object sender, EventArgs e)
        {
            _hasUnsavedChanges = true;
        }

        /// <summary>
        /// Auto-save timer tick
        /// </summary>
        private void AutoSaveTimer_Tick(object sender, EventArgs e)
        {
            if (_hasUnsavedChanges && !_saveWorker.IsBusy)
            {
                SaveNotes();
            }
        }

        /// <summary>
        /// Close button - minimize to tray thay vì đóng
        /// </summary>
        private void CloseButton_Click(object sender, EventArgs e)
        {
            HideWidget();
        }

        /// <summary>
        /// Minimize button
        /// </summary>
        private void MinimizeButton_Click(object sender, EventArgs e)
        {
            HideWidget();
        }

        /// <summary>
        /// Xử lý khi form đóng
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Minimize to tray thay vì đóng
                e.Cancel = true;
                HideWidget();
            }
            else
            {
                // Save trước khi thoát
                SaveNotesSync();
                
                // Cleanup
                UnregisterHotKey(this.Handle, HOTKEY_ID);
                _trayIcon?.Dispose();
                _autoSaveTimer?.Stop();
                _autoSaveTimer?.Dispose();
            }

            base.OnFormClosing(e);
        }

        #endregion

        #region Dragging

        private void Header_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                _dragStartPoint = e.Location;
                _dragStartLocation = this.Location;
            }
        }

        private void Header_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                int deltaX = e.X - _dragStartPoint.X;
                int deltaY = e.Y - _dragStartPoint.Y;

                this.Location = new Point(
                    _dragStartLocation.X + deltaX,
                    _dragStartLocation.Y + deltaY
                );
            }
        }

        private void Header_MouseUp(object sender, MouseEventArgs e)
        {
            _isDragging = false;
        }

        #endregion

        #region Save/Load Operations

        /// <summary>
        /// Lưu notes bất đồng bộ
        /// TIME COMPLEXITY: O(n) - n là số ký tự
        /// TARGET: < 50ms
        /// </summary>
        private void SaveNotes()
        {
            if (_saveWorker.IsBusy)
                return;

            _saveWorker.RunWorkerAsync(_notesTextBox.Text);
        }

        /// <summary>
        /// Background worker - thực hiện save
        /// TẠI SAO dùng BackgroundWorker:
        /// - File I/O có thể chậm (HDD, network drive)
        /// - Không block UI thread
        /// - Đảm bảo < 50ms từ góc nhìn user
        /// </summary>
        private void SaveWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            string content = e.Argument as string;

            try
            {
                // TẠI SAO dùng StreamWriter: Hiệu quả hơn File.WriteAllText
                // Tự động handle encoding và buffering
                using (StreamWriter writer = new StreamWriter(_notesFilePath, false, System.Text.Encoding.UTF8))
                {
                    writer.Write(content);
                }

                e.Result = true;
            }
            catch (Exception ex)
            {
                e.Result = ex.Message;
            }
        }

        /// <summary>
        /// Callback khi save hoàn tất
        /// </summary>
        private void SaveWorker_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Result is bool success && success)
            {
                _hasUnsavedChanges = false;
                // Optional: Hiển thị notification nhỏ
            }
            else if (e.Result is string error)
            {
                // Log error (không hiển thị MessageBox để tránh gián đoạn user)
                Console.WriteLine($"Save error: {error}");
            }
        }

        /// <summary>
        /// Lưu đồng bộ (dùng khi thoát app)
        /// </summary>
        private void SaveNotesSync()
        {
            try
            {
                File.WriteAllText(_notesFilePath, _notesTextBox.Text, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Sync save error: {ex.Message}");
            }
        }

        /// <summary>
        /// Load notes từ file
        /// </summary>
        private void LoadNotes()
        {
            try
            {
                if (File.Exists(_notesFilePath))
                {
                    _notesTextBox.Text = File.ReadAllText(_notesFilePath, System.Text.Encoding.UTF8);
                    _hasUnsavedChanges = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Load error: {ex.Message}");
            }
        }

        #endregion

        #region Show/Hide

        /// <summary>
        /// Hiển thị widget
        /// </summary>
        public void ShowWidget()
        {
            this.Show();
            this.Activate();
            this.BringToFront();
            _trayIcon.Visible = false;
        }

        /// <summary>
        /// Ẩn widget vào system tray
        /// </summary>
        public void HideWidget()
        {
            // Save trước khi ẩn
            if (_hasUnsavedChanges)
            {
                SaveNotes();
            }

            this.Hide();
            _trayIcon.Visible = true;

            // Optional: Hiển thị balloon tip lần đầu
            if (!_hasShownBalloonTip)
            {
                _trayIcon.ShowBalloonTip(
                    2000,
                    "Quick Notes",
                    "Widget đã được minimize. Press Ctrl+Shift+N để hiển thị lại.",
                    ToolTipIcon.Info
                );
                _hasShownBalloonTip = true;
            }
        }

        private bool _hasShownBalloonTip = false;

        #endregion

        #region Memory Management

        /// <summary>
        /// Lấy memory usage của widget (for debugging)
        /// TARGET: < 10MB
        /// </summary>
        public long GetMemoryUsage()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            return GC.GetTotalMemory(false);
        }

        #endregion

        #region Dispose

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _autoSaveTimer?.Stop();
                _autoSaveTimer?.Dispose();
                _saveWorker?.Dispose();
                _trayIcon?.Dispose();
                UnregisterHotKey(this.Handle, HOTKEY_ID);
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
