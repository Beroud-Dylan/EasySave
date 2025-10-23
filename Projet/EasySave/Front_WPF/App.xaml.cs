using Front_WPF.Logics.Classes;
using System.Windows;

namespace Front_WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            MessageBoxHandler.ErrorDialog(e.ExceptionObject.ToString());
        }
    }
}
