using System.Windows.Controls;

namespace Front_WPF.Pages.Overview
{
    /// <summary>
    /// Logique d'interaction pour OverviewTab.xaml
    /// </summary>
    public partial class OverviewTab : Page
    {
        private OverviewViewModel? viewModel;
        public OverviewTab()
        {
            viewModel = new OverviewViewModel();
            DataContext = viewModel;

            InitializeComponent();
        }
    }
}
