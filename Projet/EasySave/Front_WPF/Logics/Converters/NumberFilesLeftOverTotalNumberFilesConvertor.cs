using Front_WPF.Pages.Overview;
using Kernel.State;
using Services;
using System.Globalization;
using System.Windows.Data;

namespace Front_WPF.Logics.Converters
{
    public class NumberFilesLeftOverTotalNumberFilesConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is DisplaySavedAllProcess process)
            {
                if (process.NbFilesToCopy > 0 && process.NbFilesLeftToCopy > 0 && process.State != SaveState.ERROR)
                {
                    return string.Format(Translator.GetWordFromTranslation("load-save-saved-process", Translator.CurrentLanguage), process.NbFilesToCopy - process.NbFilesLeftToCopy, process.NbFilesToCopy);
                }
                else
                {
                    return "";
                }
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
