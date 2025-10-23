using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Front_WPF.Logics.Classes.Extensions.MVVM;

namespace Front_WPF.Pages.SaveWorkHandler
{
    /// <summary>
    /// Logique d'interaction pour SaveWorkHandlerEditWindow.xaml
    /// </summary>
    public partial class SaveWorkHandlerEditWindow : Window
    {
        public SaveWorkHandlerEditWindow(int selectedSaveWorkNumber, Action? toDoWhenAdd = null)
        {
            WindowService windowService = new WindowService(this);
            SaveWorkHandlerEditWindowViewModel viewModel = new SaveWorkHandlerEditWindowViewModel(windowService, selectedSaveWorkNumber, toDoWhenAdd);
            this.DataContext = viewModel;

            InitializeComponent();
        }
    }
}
