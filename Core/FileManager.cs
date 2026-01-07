using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DesktopOrganizer.Data;

namespace DesktopOrganizer.Core
{
    /// <summary>
    /// Class quản lý file với hỗ trợ async, real-time monitoring và undo
    /// </summary>
    public class FileManager : IDisposable
    {
        private readonly string _desktopPath;
        private readonly FileSystemWatcher _watcher;
        private readonly UndoManager _undoManager;
        private const int BATCH_SIZE = 50;

        // Định nghĩa categories và extensions
        private readonly Dictionary<string, List<string>> _categoryExtensions = new Dictionary<string, List<string>>
        {
            { "Documents", new List<string> { ".pdf", ".docx", ".doc", ".txt", ".rtf", ".odt", ".xls", ".xlsx", ".ppt", ".pptx" } },
            { "Images", new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".svg", ".webp", ".ico" } },
            { "Videos", new List<string> { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm" } },
            { "Audio", new List<string> { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".m4a" } },
            { "Apps", new List<string> { ".exe", ".lnk", ".msi" } }
        };

        public event EventHandler<FileSystemEventArgs> FileCreated;
        public event EventHandler<FileSystemEventArgs> FileDeleted;
        public event EventHandler<RenamedEventArgs> FileRenamed;

        public FileManager()
        {
            _desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            _undoManager = new UndoManager();
            
            // Khởi tạo FileSystemWatcher cho real-time monitoring
            _watcher = new FileSystemWatcher(_desktopPath)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime,
                EnableRaisingEvents = false
            };

            _watcher.Created += OnFileCreated;
            _watcher.Deleted += OnFileDeleted;
            _watcher.Renamed += OnFileRenamed;
        }

        /// <summary>
        /// Quét Desktop bất đồng bộ và trả về danh sách FileInfo
        /// </summary>
        public async Task<List<FileInfo>> ScanDesktopAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var files = Directory.GetFiles(_desktopPath)
                        .Where(f => !IsSystemFile(f))
                        .Select(f => new FileInfo(f))
                        .ToList();

                    return files;
                }
                catch (UnauthorizedAccessException ex)
                {
                    // Xử lý lỗi truy cập bị từ chối
                    Console.WriteLine($"Lỗi truy cập: {ex.Message}");
                    return new List<FileInfo>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi khi quét Desktop: {ex.Message}");
                    return new List<FileInfo>();
                }
            });
        }

        /// <summary>
        /// Phân loại files theo extension vào các categories
        /// </summary>
        public Dictionary<string, List<FileInfo>> ClassifyFiles(List<FileInfo> files)
        {
            var classified = new Dictionary<string, List<FileInfo>>();

            // Khởi tạo các category
            foreach (var category in _categoryExtensions.Keys)
            {
                classified[category] = new List<FileInfo>();
            }
            classified["Others"] = new List<FileInfo>();

            // Phân loại từng file
            foreach (var file in files)
            {
                var extension = file.Extension.ToLower();
                var categoryFound = false;

                foreach (var kvp in _categoryExtensions)
                {
                    if (kvp.Value.Contains(extension))
                    {
                        classified[kvp.Key].Add(file);
                        categoryFound = true;
                        break;
                    }
                }

                if (!categoryFound)
                {
                    classified["Others"].Add(file);
                }
            }

            return classified;
        }

        /// <summary>
        /// Di chuyển files vào các thư mục con theo category (async, batch processing)
        /// </summary>
        public async Task<MoveResult> MoveToBoxAsync(Dictionary<string, List<FileInfo>> classifiedFiles, IProgress<int> progress = null)
        {
            var result = new MoveResult();
            var totalFiles = classifiedFiles.Sum(kvp => kvp.Value.Count);
            var processedFiles = 0;

            foreach (var category in classifiedFiles)
            {
                var categoryName = category.Key;
                var files = category.Value;

                if (files.Count == 0)
                    continue;

                // Tạo thư mục đích
                var targetFolder = Path.Combine(_desktopPath, categoryName);
                
                try
                {
                    if (!Directory.Exists(targetFolder))
                    {
                        Directory.CreateDirectory(targetFolder);
                    }

                    // Xử lý files theo batch để tiết kiệm bộ nhớ
                    for (int i = 0; i < files.Count; i += BATCH_SIZE)
                    {
                        var batch = files.Skip(i).Take(BATCH_SIZE).ToList();
                        
                        await Task.Run(() =>
                        {
                            foreach (var file in batch)
                            {
                                try
                                {
                                    var targetPath = Path.Combine(targetFolder, file.Name);
                                    targetPath = GetUniqueFilePath(targetPath);

                                    // Lưu thông tin để undo
                                    _undoManager.RecordMove(file.FullName, targetPath);

                                    // Di chuyển file
                                    File.Move(file.FullName, targetPath);
                                    result.SuccessCount++;
                                }
                                catch (UnauthorizedAccessException)
                                {
                                    result.FailedFiles.Add(new FailedFile
                                    {
                                        FilePath = file.FullName,
                                        Error = "Truy cập bị từ chối"
                                    });
                                }
                                catch (IOException ex)
                                {
                                    result.FailedFiles.Add(new FailedFile
                                    {
                                        FilePath = file.FullName,
                                        Error = ex.Message
                                    });
                                }
                                catch (Exception ex)
                                {
                                    result.FailedFiles.Add(new FailedFile
                                    {
                                        FilePath = file.FullName,
                                        Error = ex.Message
                                    });
                                }

                                processedFiles++;
                                progress?.Report((int)((double)processedFiles / totalFiles * 100));
                            }
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi khi tạo thư mục {categoryName}: {ex.Message}");
                }
            }

            return result;
        }

        /// <summary>
        /// Hoàn tác thao tác di chuyển file gần nhất
        /// </summary>
        public async Task<bool> UndoLastMoveAsync()
        {
            return await _undoManager.UndoLastMoveAsync();
        }

        /// <summary>
        /// Bật/tắt real-time monitoring
        /// </summary>
        public void StartMonitoring()
        {
            _watcher.EnableRaisingEvents = true;
        }

        public void StopMonitoring()
        {
            _watcher.EnableRaisingEvents = false;
        }

        /// <summary>
        /// Kiểm tra file hệ thống
        /// </summary>
        private bool IsSystemFile(string filePath)
        {
            var fileName = Path.GetFileName(filePath).ToLower();
            var systemFiles = new[] { "desktop.ini", "thumbs.db", ".ds_store" };
            return systemFiles.Contains(fileName);
        }

        /// <summary>
        /// Tạo đường dẫn unique nếu file đã tồn tại
        /// </summary>
        private string GetUniqueFilePath(string filePath)
        {
            if (!File.Exists(filePath))
                return filePath;

            var directory = Path.GetDirectoryName(filePath);
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
            var extension = Path.GetExtension(filePath);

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

        // Event handlers cho FileSystemWatcher
        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            FileCreated?.Invoke(this, e);
        }

        private void OnFileDeleted(object sender, FileSystemEventArgs e)
        {
            FileDeleted?.Invoke(this, e);
        }

        private void OnFileRenamed(object sender, RenamedEventArgs e)
        {
            FileRenamed?.Invoke(this, e);
        }

        public void Dispose()
        {
            _watcher?.Dispose();
            _undoManager?.Dispose();
        }
    }

    /// <summary>
    /// Kết quả của thao tác di chuyển file
    /// </summary>
    public class MoveResult
    {
        public int SuccessCount { get; set; }
        public List<FailedFile> FailedFiles { get; set; } = new List<FailedFile>();
    }

    /// <summary>
    /// Thông tin file di chuyển thất bại
    /// </summary>
    public class FailedFile
    {
        public string FilePath { get; set; }
        public string Error { get; set; }
    }
}
