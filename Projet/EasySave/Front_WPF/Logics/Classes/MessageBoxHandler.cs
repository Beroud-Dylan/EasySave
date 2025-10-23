using Services;
using System.Windows;

namespace Front_WPF.Logics.Classes
{
    /// <summary>
    /// Class used to instantiate specific message boxes.
    /// </summary>
    public static class MessageBoxHandler
    {
        public static void InformationDialog(string text, string title)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }
        public static async Task InformationDialogAsync(string message, string title)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }

        public static bool ConfirmationDialog(string text, string title)
        {
            bool userAnswer = false;
            Application.Current.Dispatcher.Invoke(() =>
            {
                userAnswer = MessageBox.Show(text, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            });
            return userAnswer;
        }
        public static async Task<bool> ConfirmationDialogAsync(string message, string title)
        {
            return await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            });
        }

        public static void WarningDialog(string text, string title)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Warning);
            });
        }
        public static async Task WarningDialogAsync(string message, string title)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
            });
        }

        public static void ErrorDialog(string text, string title)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }
        public static async Task ErrorDialogAsync(string message, string title)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }
        public static void ErrorDialog(string text)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(text, Translator.GetWordFromTranslation("message-box-error-title"), MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }
        public static async Task ErrorDialogAsync(string message)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MessageBox.Show(message, Translator.GetWordFromTranslation("message-box-error-title"), MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }
    }
}
