using System;
using System.Windows.Forms;
using DesktopOrganizer.UI;

namespace DesktopOrganizer
{
    /// <summary>
    /// Điểm khởi đầu của ứng dụng Desktop Organizer
    /// </summary>
    static class Program
    {
        /// <summary>
        /// Hàm Main - điểm vào chính của ứng dụng
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Bật visual styles cho giao diện hiện đại
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Khởi chạy cửa sổ chính
            Application.Run(new MainWindow());
        }
    }
}
