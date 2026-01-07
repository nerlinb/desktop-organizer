using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Threading.Tasks;

namespace DesktopOrganizer.Data
{
    /// <summary>
    /// Quản lý undo operations sử dụng SQLite
    /// </summary>
    public class UndoManager : IDisposable
    {
        private readonly string _dbPath;
        private SQLiteConnection _connection;

        public UndoManager()
        {
            // Tạo database trong AppData
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DesktopOrganizer"
            );

            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }

            _dbPath = Path.Combine(appDataPath, "undo.db");
            InitializeDatabase();
        }

        /// <summary>
        /// Khởi tạo database và bảng
        /// </summary>
        private void InitializeDatabase()
        {
            _connection = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
            _connection.Open();

            var createTableQuery = @"
                CREATE TABLE IF NOT EXISTS FileHistory (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OriginalPath TEXT NOT NULL,
                    NewPath TEXT NOT NULL,
                    MovedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                )";

            using (var command = new SQLiteCommand(createTableQuery, _connection))
            {
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Ghi lại thao tác di chuyển file
        /// </summary>
        public void RecordMove(string originalPath, string newPath)
        {
            try
            {
                var query = "INSERT INTO FileHistory (OriginalPath, NewPath) VALUES (@original, @new)";
                
                using (var command = new SQLiteCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@original", originalPath);
                    command.Parameters.AddWithValue("@new", newPath);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi ghi undo history: {ex.Message}");
            }
        }

        /// <summary>
        /// Hoàn tác thao tác di chuyển gần nhất
        /// </summary>
        public async Task<bool> UndoLastMoveAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Lấy thao tác gần nhất
                    var query = "SELECT Id, OriginalPath, NewPath FROM FileHistory ORDER BY Id DESC LIMIT 1";
                    
                    using (var command = new SQLiteCommand(query, _connection))
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var id = reader.GetInt32(0);
                            var originalPath = reader.GetString(1);
                            var newPath = reader.GetString(2);

                            // Di chuyển file về vị trí cũ
                            if (File.Exists(newPath))
                            {
                                // Xử lý trường hợp file gốc đã tồn tại
                                if (File.Exists(originalPath))
                                {
                                    originalPath = GetUniqueFilePath(originalPath);
                                }

                                File.Move(newPath, originalPath);

                                // Xóa record khỏi database
                                var deleteQuery = "DELETE FROM FileHistory WHERE Id = @id";
                                using (var deleteCommand = new SQLiteCommand(deleteQuery, _connection))
                                {
                                    deleteCommand.Parameters.AddWithValue("@id", id);
                                    deleteCommand.ExecuteNonQuery();
                                }

                                return true;
                            }
                        }
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi khi undo: {ex.Message}");
                    return false;
                }
            });
        }

        /// <summary>
        /// Lấy lịch sử di chuyển file
        /// </summary>
        public List<MoveHistory> GetHistory(int limit = 50)
        {
            var history = new List<MoveHistory>();

            try
            {
                var query = "SELECT OriginalPath, NewPath, MovedAt FROM FileHistory ORDER BY Id DESC LIMIT @limit";
                
                using (var command = new SQLiteCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@limit", limit);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            history.Add(new MoveHistory
                            {
                                OriginalPath = reader.GetString(0),
                                NewPath = reader.GetString(1),
                                MovedAt = reader.GetDateTime(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy history: {ex.Message}");
            }

            return history;
        }

        /// <summary>
        /// Xóa toàn bộ lịch sử
        /// </summary>
        public void ClearHistory()
        {
            try
            {
                var query = "DELETE FROM FileHistory";
                using (var command = new SQLiteCommand(query, _connection))
                {
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa history: {ex.Message}");
            }
        }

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

        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }

    /// <summary>
    /// Thông tin lịch sử di chuyển file
    /// </summary>
    public class MoveHistory
    {
        public string OriginalPath { get; set; }
        public string NewPath { get; set; }
        public DateTime MovedAt { get; set; }
    }
}
