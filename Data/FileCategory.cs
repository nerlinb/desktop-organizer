using System;
using System.Collections.Generic;
using System.Linq;

namespace DesktopOrganizer.Data
{
    /// <summary>
    /// Định nghĩa các category cho file
    /// </summary>
    public class FileCategory
    {
        public string Name { get; set; }
        public string FolderName { get; set; }
        public List<string> Extensions { get; set; }
        public string IconColor { get; set; }

        public FileCategory(string name, string folderName, List<string> extensions, string iconColor = "#4A90E2")
        {
            Name = name;
            FolderName = folderName;
            Extensions = extensions;
            IconColor = iconColor;
        }

        /// <summary>
        /// Danh sách các category mặc định
        /// </summary>
        public static List<FileCategory> GetDefaultCategories()
        {
            return new List<FileCategory>
            {
                new FileCategory(
                    "Hình ảnh",
                    "Images",
                    new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".svg", ".webp", ".ico" },
                    "#E74C3C"
                ),
                new FileCategory(
                    "Tài liệu",
                    "Documents",
                    new List<string> { ".pdf", ".doc", ".docx", ".txt", ".rtf", ".odt", ".xls", ".xlsx", ".ppt", ".pptx" },
                    "#3498DB"
                ),
                new FileCategory(
                    "Video",
                    "Videos",
                    new List<string> { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm" },
                    "#9B59B6"
                ),
                new FileCategory(
                    "Âm thanh",
                    "Audio",
                    new List<string> { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".m4a" },
                    "#1ABC9C"
                ),
                new FileCategory(
                    "Nén",
                    "Archives",
                    new List<string> { ".zip", ".rar", ".7z", ".tar", ".gz", ".bz2" },
                    "#F39C12"
                ),
                new FileCategory(
                    "Code",
                    "Code",
                    new List<string> { ".cs", ".py", ".js", ".html", ".css", ".java", ".cpp", ".c", ".h", ".json", ".xml" },
                    "#2ECC71"
                ),
                new FileCategory(
                    "Cài đặt",
                    "Installers",
                    new List<string> { ".exe", ".msi", ".dmg", ".pkg", ".deb", ".rpm" },
                    "#E67E22"
                ),
                new FileCategory(
                    "Khác",
                    "Others",
                    new List<string>(),
                    "#95A5A6"
                )
            };
        }

        /// <summary>
        /// Xác định category của file dựa trên extension
        /// </summary>
        public static FileCategory GetCategoryForFile(string filePath)
        {
            var extension = System.IO.Path.GetExtension(filePath).ToLower();
            var categories = GetDefaultCategories();

            foreach (var category in categories)
            {
                if (category.Extensions.Contains(extension))
                {
                    return category;
                }
            }

            // Trả về category "Khác" nếu không tìm thấy
            return categories.Last();
        }
    }
}
