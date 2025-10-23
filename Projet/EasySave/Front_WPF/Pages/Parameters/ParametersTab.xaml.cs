using System.Windows.Controls;

namespace Front_WPF.Pages.Parameters
{
    /// <summary>
    /// Logique d'interaction pour ParametersTab.xaml
    /// </summary>
    public partial class ParametersTab : Page
    {
        private ParametersViewModel? viewModel;

        public ParametersTab()
        {
            viewModel = new ParametersViewModel();
            DataContext = viewModel;

            InitializeComponent();
        }
    }
}
