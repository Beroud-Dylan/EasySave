using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Serilog;

namespace Services
{
    public enum LogLevel
    {
        INFORMATION = 0,
        ERROR = 1,
        WARNING = 2,
    }
    public enum LogFormat
    {
        JSON = 0,
        XML = 1
    }

    /// <summary>
    /// Class used to log operations.
    /// </summary>
    public static class LogHandler
    {
        // Limitation for log file size
        private const int maxLogFileSize = 157286400; // 150 Mo

        // Get base folder of the application
        private static string basePath = AppDomain.CurrentDomain.BaseDirectory;
        private static object logLock = new object();

        public delegate void OnLogModified(List<LogDataTemplate> logs);
        public static event OnLogModified OnLogModifiedFunctions;

        // Find solution root if needed
        private readonly static string solutionPath = Directory.GetParent(basePath)?.FullName ?? basePath;
        private readonly static string appDataPath = Path.Combine(solutionPath, "AppData");
        private readonly static string logFolderPath = Path.Combine(appDataPath, "Logs");

        private static LogFormat thisLogFormat = LogFormat.JSON;
        public static LogFormat ThisLogFormat
        {
            get => thisLogFormat;
            set => thisLogFormat = value;
        }

        /// <summary>
        /// Function used to get the log file path.
        /// </summary>
        /// <returns></returns>
        public static string GetLogFilePath()
        {
            string extension = ThisLogFormat switch
            {
                LogFormat.JSON => ".json",
                LogFormat.XML => ".xml",
                _ => ".json"
            };

            // Get today's log files
            IEnumerable<string> files = Directory.GetFiles(logFolderPath).Where(file =>
            {
                string filename = Path.GetFileName(file);
                return Regex.IsMatch(filename, @$"^Log_{DateTime.Now:dd_MM_yyyy}(_\d+)?\.{extension}$");
            });

            // If there are files, we try to get the log counter
            int logCounter = 1;
            if (files.Count() > 0)
            {
                foreach (string file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    if (fileInfo.Length >= maxLogFileSize)
                    {
                        logCounter++;
                    }
                }
            }

            // We return the file path
            return Path.Combine(logFolderPath, $"Log_{DateTime.Now.ToString("dd_MM_yyyy")}_{logCounter}{extension}");
        }

        //Method writing the logs into the log file
        public static ResultWithStatus WriteInLog(string message, object? data = null, 
                                                  LogLevel logLevel = LogLevel.INFORMATION)
        {
            try
            {
                // Checks if folder exists and create it if needed
                if (!Directory.Exists(logFolderPath))
                {
                    Directory.CreateDirectory(logFolderPath);
                }

                lock (logLock)
                {
                    string logFilePath = GetLogFilePath();
                    if(!File.Exists(logFilePath))
                    {
                        File.WriteAllText(logFilePath, "[]");
                    }
                    string jsonText = File.ReadAllText(logFilePath);
                    if (string.IsNullOrEmpty(jsonText))
                    {
                        jsonText = "[]";
                    }
                    string levelAsString = logLevel switch
                    {
                        LogLevel.INFORMATION => "Information",
                        LogLevel.WARNING => "Warning",
                        LogLevel.ERROR => "Error",
                        _ => "Unknown"
                    };

                    // We get the data
                    List<LogDataTemplate> jsonData = JsonSerializer.Deserialize<List<LogDataTemplate>>(jsonText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<LogDataTemplate>();
                    jsonData.Add(new LogDataTemplate()
                    {
                        Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Message = message,
                        Level = levelAsString,
                        Data = data
                    });
                    OnLogModifiedFunctions?.Invoke(jsonData);

                    // We parse it into the log file
                    jsonText = JsonSerializer.Serialize(jsonData, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(logFilePath, jsonText, new System.Text.UTF8Encoding(false));
                }

                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERREUR : {ex.Message}");
                return new ResultWithStatus(ex.Message);
            }
        }

        public static ResultWithStatus ClearLogs()
        {
            try
            {
                if (Directory.Exists(logFolderPath))
                {
                    string[] logFiles = Directory.GetFiles(logFolderPath);

                    foreach (string logFile in logFiles)
                    {
                        File.Delete(logFile);
                    }

                    OnLogModifiedFunctions?.Invoke(new List<LogDataTemplate>());
                    return new ResultWithStatus();
                }
                else
                {
                    throw new Exception("Error : Log directory does not exist.");
                }
            }
            catch (Exception ex)
            {
                return new ResultWithStatus(ex.Message);
            }
        }

        public static void OpenLogs()
        {
            System.Diagnostics.Process.Start("explorer.exe", GetLogFilePath());
        }

    }
}
