using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesktopOrganizer.Core;

namespace DesktopOrganizer.UI
{
    /// <summary>
    /// Search control với debounce và tối ưu hóa hiệu suất
    /// </summary>
    public class SearchControl : Panel
    {
        #region Private Fields

        private TextBox _searchTextBox;
        private Button _clearButton;
        private Label _resultLabel;
        private Timer _debounceTimer;
        private CancellationTokenSource _searchCancellation;

        // TẠI SAO dùng HashSet: O(1) lookup thay vì O(n) với List
        // Khi có 1000+ files, HashSet nhanh hơn List 100-1000 lần
        private HashSet<string> _allFileNames;
        private HashSet<string> _matchedFileNames;

        // Lock để tránh race condition khi search đồng thời với file operations
        private readonly object _searchLock = new object();

        private const int DEBOUNCE_DELAY_MS = 150; // 150ms debounce

        #endregion

        #region Events

        /// <summary>
        /// Event khi kết quả search thay đổi
        /// </summary>
        public event EventHandler<SearchResultEventArgs> SearchResultChanged;

        #endregion

        #region Constructor

        public SearchControl()
        {
            _allFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _matchedFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            InitializeComponents();
            SetupDebounceTimer();
        }

        #endregion

        #region Initialization

        private void InitializeComponents()
        {
            // Setup panel
            this.Height = 50;
            this.Dock = DockStyle.Top;
            this.BackColor = Color.FromArgb(245, 245, 250);
            this.Padding = new Padding(15, 10, 15, 10);

            // Search TextBox
            _searchTextBox = new TextBox
            {
                Width = 300,
                Height = 30,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(15, 10),
                PlaceholderText = "🔍 Tìm kiếm file...",
                BorderStyle = BorderStyle.FixedSingle
            };
            _searchTextBox.TextChanged += SearchTextBox_TextChanged;

            // Clear button (X icon)
            _clearButton = new Button
            {
                Text = "✕",
                Width = 25,
                Height = 25,
                Location = new Point(_searchTextBox.Right - 28, _searchTextBox.Top + 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _clearButton.FlatAppearance.BorderSize = 0;
            _clearButton.Click += ClearButton_Click;

            // Result label
            _resultLabel = new Label
            {
                AutoSize = true,
                Location = new Point(_searchTextBox.Right + 15, _searchTextBox.Top + 5),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Text = ""
            };

            // Add controls
            this.Controls.Add(_searchTextBox);
            this.Controls.Add(_clearButton);
            this.Controls.Add(_resultLabel);
        }

        private void SetupDebounceTimer()
        {
            // TẠI SAO cần debounce timer:
            // User gõ "document.pdf" → 12 ký tự → 12 lần search
            // Với debounce: chỉ search 1 lần sau khi user ngừng gõ 150ms
            // Giảm 90% số lần search → tăng hiệu suất đáng kể
            _debounceTimer = new Timer
            {
                Interval = DEBOUNCE_DELAY_MS
            };
            _debounceTimer.Tick += DebounceTimer_Tick;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Cập nhật danh sách file để search
        /// TIME COMPLEXITY: O(n) - n là số lượng files
        /// </summary>
        public void UpdateFileList(Dictionary<string, List<System.IO.FileInfo>> classifiedFiles)
        {
            lock (_searchLock)
            {
                _allFileNames.Clear();

                // TẠI SAO dùng HashSet thay vì List:
                // HashSet.Contains() = O(1)
                // List.Contains() = O(n)
                // Với 1000 files, HashSet nhanh hơn 1000 lần!
                foreach (var category in classifiedFiles.Values)
                {
                    foreach (var file in category)
                    {
                        _allFileNames.Add(file.Name);
                    }
                }
            }
        }

        /// <summary>
        /// Thực hiện search với text hiện tại
        /// </summary>
        public void PerformSearch()
        {
            PerformSearchInternal(_searchTextBox.Text);
        }

        /// <summary>
        /// Clear search
        /// </summary>
        public void ClearSearch()
        {
            _searchTextBox.Clear();
        }

        #endregion

        #region Event Handlers

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            // Hiển thị/ẩn nút clear
            _clearButton.Visible = !string.IsNullOrEmpty(_searchTextBox.Text);

            // Cancel search trước đó (nếu có)
            _searchCancellation?.Cancel();
            _searchCancellation = new CancellationTokenSource();

            // Reset debounce timer
            _debounceTimer.Stop();
            _debounceTimer.Start();
        }

        private void DebounceTimer_Tick(object sender, EventArgs e)
        {
            _debounceTimer.Stop();

            // Thực hiện search sau khi user ngừng gõ
            string searchText = _searchTextBox.Text;
            PerformSearchInternal(searchText);
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearSearch();
        }

        #endregion

        #region Search Logic

        /// <summary>
        /// Thực hiện search với tối ưu hóa hiệu suất
        /// TIME COMPLEXITY ANALYSIS:
        /// - Best case (empty search): O(1)
        /// - Average case: O(n * m) where n = số files, m = độ dài search text
        /// - Worst case: O(n * m)
        /// 
        /// OPTIMIZATION:
        /// - Dùng HashSet thay vì List: O(1) add thay vì O(n)
        /// - StringComparison.OrdinalIgnoreCase: nhanh hơn ToLower()
        /// - Lock mechanism: tránh race condition
        /// </summary>
        private void PerformSearchInternal(string searchText)
        {
            lock (_searchLock)
            {
                _matchedFileNames.Clear();

                // EDGE CASE 1: Empty search → trả về tất cả files
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    _matchedFileNames = new HashSet<string>(_allFileNames, StringComparer.OrdinalIgnoreCase);
                    UpdateResultLabel(_matchedFileNames.Count, _allFileNames.Count);
                    RaiseSearchResultChanged();
                    return;
                }

                // EDGE CASE 2: Special characters trong filename
                // Escape special regex characters nếu cần
                string normalizedSearch = searchText.Trim();

                // TẠI SAO dùng IndexOf thay vì Contains:
                // IndexOf với StringComparison.OrdinalIgnoreCase nhanh hơn
                // ToLower() + Contains() vì không cần tạo string mới
                foreach (string fileName in _allFileNames)
                {
                    // TIME COMPLEXITY: O(m) - m là độ dài filename
                    if (fileName.IndexOf(normalizedSearch, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        // HashSet.Add() = O(1) average case
                        _matchedFileNames.Add(fileName);
                    }
                }

                UpdateResultLabel(_matchedFileNames.Count, _allFileNames.Count);
                RaiseSearchResultChanged();
            }
        }

        /// <summary>
        /// Cập nhật label hiển thị kết quả
        /// </summary>
        private void UpdateResultLabel(int matchCount, int totalCount)
        {
            if (string.IsNullOrWhiteSpace(_searchTextBox.Text))
            {
                _resultLabel.Text = $"{totalCount} files";
                _resultLabel.ForeColor = Color.Gray;
            }
            else
            {
                _resultLabel.Text = $"{matchCount} / {totalCount} files";
                _resultLabel.ForeColor = matchCount > 0 ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
            }
        }

        /// <summary>
        /// Raise event khi kết quả search thay đổi
        /// </summary>
        private void RaiseSearchResultChanged()
        {
            SearchResultChanged?.Invoke(this, new SearchResultEventArgs
            {
                MatchedFileNames = new HashSet<string>(_matchedFileNames),
                SearchText = _searchTextBox.Text
            });
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Kiểm tra xem file có match với search không
        /// TIME COMPLEXITY: O(1) - HashSet lookup
        /// </summary>
        public bool IsFileMatched(string fileName)
        {
            lock (_searchLock)
            {
                // TẠI SAO đây là O(1):
                // HashSet sử dụng hash table internally
                // Contains() chỉ cần tính hash và lookup → constant time
                return _matchedFileNames.Contains(fileName);
            }
        }

        /// <summary>
        /// Lấy số lượng kết quả match
        /// </summary>
        public int GetMatchCount()
        {
            lock (_searchLock)
            {
                return _matchedFileNames.Count;
            }
        }

        #endregion

        #region Dispose

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _debounceTimer?.Dispose();
                _searchCancellation?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }

    #region Event Args

    /// <summary>
    /// Event args cho search result
    /// </summary>
    public class SearchResultEventArgs : EventArgs
    {
        public HashSet<string> MatchedFileNames { get; set; }
        public string SearchText { get; set; }
    }

    #endregion
}
