using Front_WPF.Logics;
using Kernel.Data;
using Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Front_WPF.Pages.SaveLauncher
{
    /// <summary>
    /// Logique d'interaction pour SaveLauncherTab.xaml
    /// </summary>
    public partial class SaveLauncherTab : Page
    {
        private SaveLauncherViewModel? viewModel;

        public SaveLauncherTab()
        {
            viewModel = new SaveLauncherViewModel();
            DataContext = viewModel;

            // We subscribe to events
            Translator.OnLanguageModifiedEvent += SetHeaders;
            SharedDataBetweenWindows.OnMainWindowClosedEvent += OnMainWindowClosed;

            InitializeComponent();
            SetHeaders();
        }

        #region Navigation
        private void TextBoxNameFilterText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                TextBoxSourcePathFilterText.Focus();
            }
        }
        private void TextBoxSourcePathFilterText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                TextBoxDestPathFilterText.Focus();
            }
        }
        private void TextBoxDestPathFilterText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return && viewModel != null && viewModel.ResearchCommand.CanExecute(null))
            {
                viewModel.ResearchCommand.Execute(null);
            }
        }
        #endregion

        #region Handle Updates
        private void SetHeaders()
        {
            if(viewModel == null && DataGridExistingData.Columns.Count >= 5 && DataGridApplyData.Columns.Count >= 5) { return; }

            Application.Current.Dispatcher.Invoke(() =>
            {
                DataGridExistingData.Columns[0].Header = viewModel.HeaderNumberText;
                DataGridExistingData.Columns[1].Header = viewModel.HeaderNameText;
                DataGridExistingData.Columns[2].Header = viewModel.HeaderSourcePathText;
                DataGridExistingData.Columns[3].Header = viewModel.HeaderDestPathText;
                DataGridExistingData.Columns[4].Header = viewModel.HeaderTypeText;

                DataGridApplyData.Columns[0].Header = viewModel.HeaderNumberText;
                DataGridApplyData.Columns[1].Header = viewModel.HeaderNameText;
                DataGridApplyData.Columns[2].Header = viewModel.HeaderSourcePathText;
                DataGridApplyData.Columns[3].Header = viewModel.HeaderDestPathText;
                DataGridApplyData.Columns[4].Header = viewModel.HeaderTypeText;
            });
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(viewModel == null) { return; }

            ObservableCollection<SaveWork> selectedItems = new ObservableCollection<SaveWork>();
            foreach (SaveWork item in DataGridExistingData.SelectedItems)
            {
                selectedItems.Add(item);
            }
            viewModel.SelectedExistingSaveWorks = selectedItems;
        }
        #endregion

        #region Close Window
        private bool unsubscribeOnce = false;
        private void OnMainWindowClosed()
        {
            // We unsubscribe to events
            if (!unsubscribeOnce)
            {
                Translator.OnLanguageModifiedEvent -= SetHeaders;
                SharedDataBetweenWindows.OnMainWindowClosedEvent -= OnMainWindowClosed;
                unsubscribeOnce = true;
            }
        }
        #endregion
    }
}
