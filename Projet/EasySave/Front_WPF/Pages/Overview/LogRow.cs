using Services;

namespace Front_WPF.Pages.Overview
{
    public class LogRow
    {
        public string LogMessage { get; set; } = string.Empty;
        public LogLevel LogType { get; set; }
        public DateTime LogDate { get; set; }
    }
}
