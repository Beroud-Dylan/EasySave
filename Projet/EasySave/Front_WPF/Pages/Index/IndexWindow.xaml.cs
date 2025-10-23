using Front_WPF.Logics;
using System.Windows;
using System.Windows.Media.Animation;

namespace Front_WPF.Pages.Index
{
    /// <summary>
    /// Interaction logic for IndexWindow.xaml
    /// </summary>
    public partial class IndexWindow : Window
    {
        private IndexWindowViewModel? viewModel = null;

        public IndexWindow()
        {
            viewModel = new IndexWindowViewModel();
            this.DataContext = viewModel;
            viewModel.OnSideBarChangedFunctions += LaunchSidebarAnimation;

            InitializeComponent();
        }
        
        /// <summary>
        /// Function used to launch the sidebar animation whether we're trying to open or close it.
        /// </summary>
        /// <param name="isOpen">The final state of the sidebar.</param>
        private void LaunchSidebarAnimation(bool isOpen)
        {
            if(isOpen)
            {
                var storyboard = (Storyboard)FindResource("ExpandSidebar");
                storyboard.Begin();
            }
            else
            {
                var storyboard = (Storyboard)FindResource("CollapseSidebar");
                storyboard.Begin();
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // We unsubscribe to the events
            if (viewModel != null)
            {
                viewModel.OnSideBarChangedFunctions -= LaunchSidebarAnimation;
            }
            // We close the main window
            SharedDataBetweenWindows.CloseMainWindow();
        }
    }
}
