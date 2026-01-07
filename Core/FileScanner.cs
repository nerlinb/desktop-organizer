using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DesktopOrganizer.Core
{
    /// <summary>
    /// Class quét và phân tích các file trên Desktop
    /// </summary>
    public class FileScanner
    {
        private readonly string _desktopPath;

        public FileScanner()
        {
            // Lấy đường dẫn Desktop của user hiện tại
            _desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        /// <summary>
        /// Quét tất cả file trên Desktop
        /// </summary>
        /// <returns>Danh sách đường dẫn file</returns>
        public List<string> ScanDesktopFiles()
        {
            try
            {
                var files = Directory.GetFiles(_desktopPath)
                    .Where(f => !IsSystemFile(f))
                    .ToList();
                
                return files;
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Lỗi khi quét Desktop: {ex.Message}");
                return new List<string>();
            }
        }

        /// <summary>
        /// Lấy thông tin chi tiết của file
        /// </summary>
        public FileInfo GetFileInfo(string filePath)
        {
            return new FileInfo(filePath);
        }

        /// <summary>
        /// Kiểm tra xem có phải file hệ thống không
        /// </summary>
        private bool IsSystemFile(string filePath)
        {
            var fileName = Path.GetFileName(filePath);
            var systemFiles = new[] { "desktop.ini", "thumbs.db" };
            
            return systemFiles.Contains(fileName.ToLower());
        }

        /// <summary>
        /// Lấy đường dẫn Desktop
        /// </summary>
        public string GetDesktopPath()
        {
            return _desktopPath;
        }
    }
}
