using System.Globalization;
using System.Windows.Data;

namespace Front_WPF.Logics.Converters
{
    public class DateOnlyToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value == null)
            {
                return "";
            }

            if (DateTime.TryParse(value.ToString(), out DateTime dateTime))
            {
                return dateTime.Date.ToString("dd/MM/yyyy");
            }
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return "";
            }

            if (DateTime.TryParse(value.ToString(), out DateTime dateTime))
            {
                return dateTime.Date.ToString("dd/MM/yyyy");
            }
            return value.ToString();
        }
    }

    public class HourOnlyToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return "";
            }

            if (DateTime.TryParse(value.ToString(), out DateTime dateTime))
            {
                return $"{dateTime.Hour.ToString("D2")}:{dateTime.Minute.ToString("D2")}:{dateTime.Second.ToString("D2")}";
            }
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return "";
            }

            if (DateTime.TryParse(value.ToString(), out DateTime dateTime))
            {
                return $"{dateTime.Hour.ToString("D2")}:{dateTime.Minute.ToString("D2")}:{dateTime.Second.ToString("D2")}";
            }
            return value.ToString();
        }
    }
}
