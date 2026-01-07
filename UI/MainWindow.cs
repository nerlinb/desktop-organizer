using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesktopOrganizer.Core;
using DesktopOrganizer.Data;

namespace DesktopOrganizer.UI
{
    /// <summary>
    /// Cửa sổ chính của ứng dụng Desktop Organizer
    /// Tích hợp SearchControl, BoxControl và FileManager
    /// </summary>
    public partial class MainWindow : Form
    {
        #region Private Fields

        private SearchControl _searchControl;
        private Button _scanButton;
        private Button _organizeButton;
        private Button _undoButton;
        private Label _statusLabel;
        private Panel _boxContainer;
        private FileManager _fileManager;
        
        private Dictionary<string, List<System.IO.FileInfo>> _classifiedFiles;
        private Dictionary<string, BoxControl> _boxes;

        // Màu sắc cho từng category
        private readonly Dictionary<string, Color> _categoryColors = new Dictionary<string, Color>
        {
            { "Documents", Color.FromArgb(52, 152, 219) },
            { "Images", Color.FromArgb(231, 76, 60) },
            { "Videos", Color.FromArgb(155, 89, 182) },
            { "Audio", Color.FromArgb(26, 188, 156) },
            { "Apps", Color.FromArgb(230, 126, 34) },
            { "Code", Color.FromArgb(46, 204, 113) },
            { "Archives", Color.FromArgb(241, 196, 15) },
            { "Others", Color.FromArgb(149, 165, 166) }
        };

        #endregion

        public MainWindow()
        {
            InitializeComponent();
            InitializeCustomUI();
            InitializeFileManager();
        }

        #region Initialization

        /// <summary>
        /// Khởi tạo giao diện tùy chỉnh
        /// </summary>
        private void InitializeCustomUI()
        {
            // Cấu hình cửa sổ
            this.Text = "Desktop Organizer";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);
            this.BackColor = Color.FromArgb(240, 240, 245);

            // Search Control ở top
            _searchControl = new SearchControl
            {
                Dock = DockStyle.Top
            };
            _searchControl.SearchResultChanged += SearchControl_SearchResultChanged;
            this.Controls.Add(_searchControl);

            // Toolbar panel
            Panel toolbarPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            // Scan button
            _scanButton = CreateButton("🔍 Quét Desktop", 15, 15, 150);
            _scanButton.Click += ScanButton_Click;
            toolbarPanel.Controls.Add(_scanButton);

            // Organize button
            _organizeButton = CreateButton("📁 Tổ chức", 180, 15, 150);
            _organizeButton.Click += OrganizeButton_Click;
            _organizeButton.Enabled = false;
            toolbarPanel.Controls.Add(_organizeButton);

            // Undo button
            _undoButton = CreateButton("↶ Hoàn tác", 345, 15, 120);
            _undoButton.Click += UndoButton_Click;
            toolbarPanel.Controls.Add(_undoButton);

            // Status label
            _statusLabel = new Label
            {
                AutoSize = true,
                Location = new Point(480, 22),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Text = "Sẵn sàng"
            };
            toolbarPanel.Controls.Add(_statusLabel);

            this.Controls.Add(toolbarPanel);

            // Box container (scrollable)
            _boxContainer = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(240, 240, 245),
                Padding = new Padding(20)
            };
            this.Controls.Add(_boxContainer);

            _boxes = new Dictionary<string, BoxControl>();
        }

        /// <summary>
        /// Khởi tạo FileManager
        /// </summary>
        private void InitializeFileManager()
        {
            _fileManager = new FileManager();
            
            // Đăng ký events cho real-time monitoring
            _fileManager.FileCreated += (s, e) => UpdateStatus($"File mới: {System.IO.Path.GetFileName(e.FullPath)}");
            _fileManager.FileDeleted += (s, e) => UpdateStatus($"File đã xóa: {System.IO.Path.GetFileName(e.FullPath)}");
        }

        /// <summary>
        /// Tạo button với style thống nhất
        /// </summary>
        private Button CreateButton(string text, int x, int y, int width)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 35),
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Quét Desktop và hiển thị files
        /// </summary>
        private async void ScanButton_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateStatus("Đang quét Desktop...");
                _scanButton.Enabled = false;

                // Quét files bất đồng bộ
                var files = await _fileManager.ScanDesktopAsync();
                
                // Phân loại files
                _classifiedFiles = _fileManager.ClassifyFiles(files);

                // Cập nhật search control
                _searchControl.UpdateFileList(_classifiedFiles);

                // Tạo boxes
                CreateBoxes();

                UpdateStatus($"Đã quét {files.Count} files");
                _organizeButton.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi quét Desktop: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Lỗi khi quét");
            }
            finally
            {
                _scanButton.Enabled = true;
            }
        }

        /// <summary>
        /// Tổ chức files vào các thư mục
        /// </summary>
        private async void OrganizeButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc muốn di chuyển files vào các thư mục tương ứng?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                UpdateStatus("Đang tổ chức files...");
                _organizeButton.Enabled = false;

                // Progress handler
                var progress = new Progress<int>(percent =>
                {
                    UpdateStatus($"Đang xử lý: {percent}%");
                });

                // Di chuyển files
                var moveResult = await _fileManager.MoveToBoxAsync(_classifiedFiles, progress);

                // Hiển thị kết quả
                string message = $"Đã tổ chức {moveResult.SuccessCount} files thành công!";
                if (moveResult.FailedFiles.Count > 0)
                {
                    message += $"\n{moveResult.FailedFiles.Count} files thất bại.";
                }

                MessageBox.Show(message, "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateStatus("Hoàn tất tổ chức");

                // Quét lại
                ScanButton_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tổ chức: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Lỗi khi tổ chức");
            }
            finally
            {
                _organizeButton.Enabled = true;
            }
        }

        /// <summary>
        /// Hoàn tác thao tác gần nhất
        /// </summary>
        private async void UndoButton_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateStatus("Đang hoàn tác...");
                _undoButton.Enabled = false;

                bool success = await _fileManager.UndoLastMoveAsync();

                if (success)
                {
                    MessageBox.Show("Đã hoàn tác thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateStatus("Đã hoàn tác");
                    
                    // Quét lại
                    ScanButton_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Không có thao tác nào để hoàn tác.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateStatus("Không có gì để hoàn tác");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hoàn tác: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Lỗi khi hoàn tác");
            }
            finally
            {
                _undoButton.Enabled = true;
            }
        }

        /// <summary>
        /// Xử lý khi kết quả search thay đổi
        /// </summary>
        private void SearchControl_SearchResultChanged(object sender, SearchResultEventArgs e)
        {
            // Highlight các boxes có files match
            foreach (var kvp in _boxes)
            {
                string category = kvp.Key;
                BoxControl box = kvp.Value;

                if (_classifiedFiles.ContainsKey(category))
                {
                    // Đếm số files match trong category này
                    int matchCount = _classifiedFiles[category]
                        .Count(f => _searchControl.IsFileMatched(f.Name));

                    // Cập nhật file count
                    box.FileCount = matchCount;

                    // Làm mờ box nếu không có file nào match
                    box.Opacity = matchCount > 0 ? 1.0 : 0.4;
                }
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Tạo boxes cho mỗi category
        /// </summary>
        private void CreateBoxes()
        {
            // Xóa boxes cũ
            _boxContainer.Controls.Clear();
            _boxes.Clear();

            int x = 20, y = 20;
            int boxWidth = 280;
            int boxHeight = 200;
            int spacing = 20;
            int columns = (_boxContainer.Width - 40) / (boxWidth + spacing);

            int col = 0;

            foreach (var category in _classifiedFiles)
            {
                string categoryName = category.Key;
                int fileCount = category.Value.Count;

                // Tạo box
                var box = new BoxControl
                {
                    BoxTitle = categoryName,
                    BoxColor = _categoryColors.ContainsKey(categoryName) 
                        ? _categoryColors[categoryName] 
                        : Color.Gray,
                    FileCount = fileCount,
                    Location = new Point(x, y),
                    Size = new Size(boxWidth, boxHeight)
                };

                _boxContainer.Controls.Add(box);
                _boxes[categoryName] = box;

                // Tính vị trí box tiếp theo
                col++;
                if (col >= columns)
                {
                    col = 0;
                    x = 20;
                    y += boxHeight + spacing;
                }
                else
                {
                    x += boxWidth + spacing;
                }
            }
        }

        /// <summary>
        /// Cập nhật status label
        /// </summary>
        private void UpdateStatus(string message)
        {
            if (_statusLabel.InvokeRequired)
            {
                _statusLabel.Invoke(new Action(() => _statusLabel.Text = message));
            }
            else
            {
                _statusLabel.Text = message;
            }
        }

        #endregion

        #region Dispose

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fileManager?.Dispose();
                _searchControl?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
