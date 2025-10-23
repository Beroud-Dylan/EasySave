using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using Front.Pages.Overview;
using Services;

namespace Front.Logics.Converters
{
    public class LogRowTypeToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is LogRow logRow)
            {
                return logRow.LogType switch
                {
                    LogLevel.INFORMATION => Brushes.Green,
                    LogLevel.WARNING => Brushes.Orange,
                    LogLevel.ERROR => Brushes.Red,
                    _ => Brushes.Black
                };
            }
            return Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
