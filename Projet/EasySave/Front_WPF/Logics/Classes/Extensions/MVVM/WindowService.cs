

using System.Windows;

namespace Front_WPF.Logics.Classes.Extensions.MVVM
{
    public interface IWindowService
    {
        public Window window { get; set; }

        public void Close();
    }

    public class WindowService : IWindowService
    {
        public Window window { get; set;}

        public void Close()
        {
            window.Close();
        }

        public WindowService(Window window)
        {
            this.window = window;
        }
    }
}
