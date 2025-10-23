using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Front_WPF.Pages.SaveWorkHandler
{
    /// <summary>
    /// Logique d'interaction pour SaveWorkHandlerAddWindow.xaml
    /// </summary>
    public partial class SaveWorkHandlerAddWindow : Window
    {
        public SaveWorkHandlerAddWindow(Action? toDoWhenAdd = null)
        {
            WindowService windowService = new WindowService(this);
            SaveWorkHandlerAddWindowViewModel viewModel = new SaveWorkHandlerAddWindowViewModel(windowService, toDoWhenAdd);
            this.DataContext = viewModel;

            InitializeComponent();
        }
    }
}
