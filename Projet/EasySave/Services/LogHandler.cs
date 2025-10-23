using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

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
        private const int maxTimeoutInMilliseconds = 5000;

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
            // Checks if folder exists and create it if needed
            Directory.CreateDirectory(logFolderPath);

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
        public static ResultWithStatus WriteInLog(string message, LogLevel logLevel = LogLevel.INFORMATION, object ? data = null)
        {
            bool isLockTaken = false;
            Monitor.TryEnter(logLock, TimeSpan.FromMilliseconds(maxTimeoutInMilliseconds), ref isLockTaken);
            if (!isLockTaken)
            {
                return new ResultWithStatus("Log File Locked");
            }

            try
            {
                lock (logLock)
                {
                    string logFilePath = GetLogFilePath();
                    if (!File.Exists(logFilePath))
                    {
                        File.Create(logFilePath);
                    }
                    string levelAsString = logLevel switch
                    {
                        LogLevel.INFORMATION => "Information",
                        LogLevel.WARNING => "Warning",
                        LogLevel.ERROR => "Error",
                        _ => "Unknown"
                    };
                    string logText = File.ReadAllText(logFilePath);

                    // We get the data
                    List<LogDataTemplate> logData = new List<LogDataTemplate>();
                    switch (ThisLogFormat)
                    {
                        case LogFormat.JSON:
                        default:
                            // We put a default value if there is no text
                            if (string.IsNullOrEmpty(logText))
                            {
                                logText = "[]";
                            }
                            logData = JsonSerializer.Deserialize<List<LogDataTemplate>>(logText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<LogDataTemplate>();
                            break;
                        case LogFormat.XML:
                            // We put a default value if there is no text
                            if (string.IsNullOrEmpty(logText))
                            {
                                logText = logText = "<?xml version=\"1.0\" encoding=\"utf-8\"?><ArrayOfLogDataTemplateXML></ArrayOfLogDataTemplateXML>";
                            }

                            // We deserialize as an xml list
                            List<LogDataTemplateXML> xmlData = new List<LogDataTemplateXML>();
                            var xmlSerializer = new XmlSerializer(typeof(List<LogDataTemplateXML>));
                            using (var stringReader = new StringReader(logText))
                            {
                                xmlData = (List<LogDataTemplateXML>)xmlSerializer.Deserialize(stringReader) ?? new List<LogDataTemplateXML>();
                            }

                            // We turn it into a normal LogDataTemplate
                            foreach (LogDataTemplateXML log in xmlData)
                            {
                                logData.Add(new LogDataTemplate(log));
                            }
                            break;
                    }

                    // We add the new log and update
                    logData.Add(new LogDataTemplate()
                    {
                        Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Message = message,
                        Level = levelAsString,
                        Data = data
                    });
                    OnLogModifiedFunctions?.Invoke(logData);

                    // We parse it into the log file
                    switch (ThisLogFormat)
                    {
                        case LogFormat.JSON:
                            logText = JsonSerializer.Serialize(logData, new JsonSerializerOptions { WriteIndented = true });
                            File.WriteAllText(logFilePath, logText, new System.Text.UTF8Encoding(false));
                            break;

                        case LogFormat.XML:
                            // We transform the log data list into an XML compatible one
                            List<LogDataTemplateXML> xmlData = new List<LogDataTemplateXML>();
                            foreach (LogDataTemplate log in logData)
                            {
                                xmlData.Add(new LogDataTemplateXML(log));
                            }

                            // We serialize it
                            var xmlSerializer = new XmlSerializer(typeof(List<LogDataTemplateXML>));
                            using (var stringWriter = new StringWriter())
                            {
                                using (var xmlWriter = System.Xml.XmlWriter.Create(stringWriter, new System.Xml.XmlWriterSettings { Indent = true }))
                                {
                                    xmlSerializer.Serialize(xmlWriter, xmlData);
                                }
                                string dataToWrite = stringWriter.ToString();
                                File.WriteAllText(logFilePath, dataToWrite, new System.Text.UTF8Encoding(false));
                            }
                            break;
                    }
                }

                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR : {ex.Message}");
                return new ResultWithStatus(ex.Message);
            }
            finally
            {
                Monitor.Exit(logLock);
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

        public static ResultWithStatus SetThisLogFormat(LogFormat logFormat)
        {
            try
            {
                ThisLogFormat = logFormat;
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                return new ResultWithStatus(ex.Message);
            }
        }
    }
}
