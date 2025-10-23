using System.Globalization;
using System.Windows.Data;
using Front_WPF.Pages.Overview;
using Services;

namespace Front_WPF.Logics.Converters
{
    public class LogRowToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is LogRow logRow)
            {
                string logString = logRow.LogType switch
                {
                    LogLevel.INFORMATION => "INFO",
                    LogLevel.WARNING => "WARN",
                    LogLevel.ERROR => "ERROR",
                    _ => "INFO"
                };

                return $"[{logString}] {logRow.LogDate:yyyy-MM-dd HH:mm:ss} - {logRow.LogMessage}";
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
