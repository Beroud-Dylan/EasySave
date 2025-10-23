using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Services;
using Kernel.Data;
using Front_WPF.Logics;
using static Front_WPF.Logics.SharedDataBetweenWindows;
using System.Reflection.PortableExecutable;
using System.Collections.ObjectModel;

namespace Front_WPF.Pages.SaveWorkHandler
{
    /// <summary>
    /// Logique d'interaction pour SaveWorkHandlerTab.xaml
    /// </summary>
    public partial class SaveWorkHandlerTab : Page
    {
        private SaveWorkHandlerTabViewModel? viewModel = null;

        public SaveWorkHandlerTab()
        {
            viewModel = new SaveWorkHandlerTabViewModel();
            this.DataContext = viewModel;

            // We subscribe to events
            Translator.OnLanguageModifiedEvent += SetHeaders;
            SharedDataBetweenWindows.OnMainWindowClosedEvent += OnMainWindowClosed;

            InitializeComponent();
            SetHeaders();
        }

        #region Navigation
        private void TextBoxSaveName_KeyDown(object sender, KeyEventArgs e)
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
            if (viewModel == null && DataGridData.Columns.Count >= 5 && DataGridData.Columns.Count >= 5) { return; }

            Application.Current.Dispatcher.Invoke(() =>
            {
                DataGridData.Columns[0].Header = viewModel.HeaderNumberText;
                DataGridData.Columns[1].Header = viewModel.HeaderNameText;
                DataGridData.Columns[2].Header = viewModel.HeaderSourcePathText;
                DataGridData.Columns[3].Header = viewModel.HeaderDestPathText;
                DataGridData.Columns[4].Header = viewModel.HeaderTypeText;
            });
        }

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

        private void CopyCellContent(object sender, RoutedEventArgs e)
        {
            // On récupère la cellule actuellement sélectionnée
            var cellInfo = DataGridData.CurrentCell;

            // On vérifie que la cellule contient des données
            if (cellInfo != null && cellInfo.Item != null && viewModel != null)
            {
                SaveWork item =  cellInfo.Item as SaveWork;
                string cellHeader = cellInfo.Column.Header.ToString().ToLower();
                if (item != null)
                {
                    if(cellHeader == viewModel.HeaderNumberText.ToLower())
                    {
                        Clipboard.SetText(item.Number.ToString());
                    }
                    else if (cellHeader == viewModel.HeaderNameText.ToLower())
                    {
                        Clipboard.SetText(item.Name);
                    }
                    else if (cellHeader == viewModel.HeaderSourcePathText.ToLower())
                    {
                        Clipboard.SetText(item.SourcePath);
                    }
                    else if (cellHeader == viewModel.HeaderDestPathText.ToLower())
                    {
                        Clipboard.SetText(item.DestPath);
                    }
                    else if (cellHeader == viewModel.HeaderTypeText.ToLower())
                    {
                        Clipboard.SetText(EnumToStringConvertor.ToCustomString(item.Type));
                    }
                    else
                    {
                        LogHandler.WriteInLog(Translator.GetWordFromTranslation("copy-to-clipboard-error"), LogLevel.WARNING);
                    }
                }
            }
        }
    }
}
