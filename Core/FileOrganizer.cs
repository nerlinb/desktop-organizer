using System;
using System.IO;
using System.Collections.Generic;
using DesktopOrganizer.Data;

namespace DesktopOrganizer.Core
{
    /// <summary>
    /// Class tổ chức và di chuyển file vào các thư mục phù hợp
    /// </summary>
    public class FileOrganizer
    {
        private readonly string _desktopPath;

        public FileOrganizer()
        {
            _desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        /// <summary>
        /// Tổ chức file vào thư mục theo category
        /// </summary>
        public bool OrganizeFile(string filePath, FileCategory category)
        {
            try
            {
                // Tạo thư mục đích nếu chưa tồn tại
                string targetFolder = Path.Combine(_desktopPath, category.FolderName);
                
                if (!Directory.Exists(targetFolder))
                {
                    Directory.CreateDirectory(targetFolder);
                }

                // Di chuyển file
                string fileName = Path.GetFileName(filePath);
                string targetPath = Path.Combine(targetFolder, fileName);

                // Xử lý trường hợp file đã tồn tại
                targetPath = GetUniqueFilePath(targetPath);

                File.Move(filePath, targetPath);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tổ chức file: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Tổ chức tất cả file trên Desktop
        /// </summary>
        public int OrganizeAllFiles(Dictionary<string, FileCategory> fileCategories)
        {
            int organizedCount = 0;

            foreach (var kvp in fileCategories)
            {
                if (OrganizeFile(kvp.Key, kvp.Value))
                {
                    organizedCount++;
                }
            }

            return organizedCount;
        }

        /// <summary>
        /// Tạo đường dẫn file unique nếu file đã tồn tại
        /// </summary>
        private string GetUniqueFilePath(string filePath)
        {
            if (!File.Exists(filePath))
                return filePath;

            string directory = Path.GetDirectoryName(filePath);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
            string extension = Path.GetExtension(filePath);

            int counter = 1;
            string newPath;

            do
            {
                newPath = Path.Combine(directory, $"{fileNameWithoutExt} ({counter}){extension}");
                counter++;
            }
            while (File.Exists(newPath));

            return newPath;
        }
    }
}
