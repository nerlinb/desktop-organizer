using System;
using System.Drawing;
using System.Windows.Forms;

namespace DesktopOrganizer.Widgets
{
    /// <summary>
    /// Widget hiển thị danh sách file
    /// </summary>
    public class FileListWidget : UserControl
    {
        private ListView listView;

        public FileListWidget()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Khởi tạo ListView
            listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };

            // Thêm các cột
            listView.Columns.Add("Tên file", 300);
            listView.Columns.Add("Loại", 120);
            listView.Columns.Add("Kích thước", 100);
            listView.Columns.Add("Ngày sửa", 150);

            // Thêm vào control
            this.Controls.Add(listView);
            this.BackColor = Color.White;
        }

        /// <summary>
        /// Thêm file vào danh sách
        /// </summary>
        public void AddFile(string fileName, string category, string size, string modifiedDate)
        {
            var item = new ListViewItem(fileName);
            item.SubItems.Add(category);
            item.SubItems.Add(size);
            item.SubItems.Add(modifiedDate);
            
            listView.Items.Add(item);
        }

        /// <summary>
        /// Xóa tất cả file trong danh sách
        /// </summary>
        public void ClearFiles()
        {
            listView.Items.Clear();
        }

        /// <summary>
        /// Lấy file được chọn
        /// </summary>
        public ListViewItem GetSelectedFile()
        {
            if (listView.SelectedItems.Count > 0)
            {
                return listView.SelectedItems[0];
            }
            return null;
        }
    }
}
