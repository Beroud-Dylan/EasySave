using Kernel.Data;
using Kernel.State;
using System.Globalization;
using System.Windows.Data;

namespace Front_WPF.Logics.Converters
{
    public class SaveStateToStringConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is SaveState state)
            {
                return EnumToStringConvertor.ToCustomString(state);
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
