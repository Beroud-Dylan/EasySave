using System.Globalization;
using System.Windows.Data;

namespace Front_WPF.Logics.Converters
{
    public class InverseBooleanConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isVisible = (bool)value;
            return !isVisible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isVisible = (bool)value;
            return !isVisible;
        }
    }
}
