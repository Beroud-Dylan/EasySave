using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Front_WPF.Logics;
using Front_WPF.Logics.Classes;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using Graphics.Logics.Classes.Extensions;
using Kernel.Data;
using Kernel.Operations.SaveWorks;
using Services;

namespace Front_WPF.Pages.SaveWorkHandler
{
    public class SaveWorkHandlerTabViewModel : ViewModel
    {
        #region Variables 
        private ObservableCollection<SaveWork> saveworks = new ObservableCollection<SaveWork>();
        public ObservableCollection<SaveWork> SaveWorks
        {
            get => saveworks;
            set => SetProperty(ref saveworks, value);
        }

        private SaveWork? selectedSaveWork = null;
        public SaveWork? SelectedSaveWork
        {
            get => selectedSaveWork;
            set => SetProperty(ref selectedSaveWork, value);
        }

        private string namesearchtext = "";
        public string NameSearchText
        {
            get => namesearchtext;
            set => SetProperty(ref namesearchtext, value);
        }
        private string sourcePathFilter = "";
        public string SourcePathFilter
        {
            get => sourcePathFilter;
            set => SetProperty(ref sourcePathFilter, value);
        }
        private string destPathFilter = "";
        public string DestPathFilter
        {
            get => destPathFilter;
            set => SetProperty(ref destPathFilter, value);
        }
        #endregion

        #region Translation Texts
        private string addsaveworkbuttontext = "";
        public string AddSaveWorkButtonText
        {
            get => addsaveworkbuttontext;
            set => SetProperty(ref addsaveworkbuttontext, value);
        }
        private string addSaveWorkButtonTooltip = "";
        public string AddSaveWorkButtonTooltip
        {
            get => addSaveWorkButtonTooltip;
            set => SetProperty(ref addSaveWorkButtonTooltip, value);
        }
        private string editsaveworkbuttontext = "";
        public string EditSaveWorkButtonText
        {
            get => editsaveworkbuttontext;
            set => SetProperty(ref editsaveworkbuttontext, value);
        }
        private string editSaveWorkButtonTooltip = "";
        public string EditSaveWorkButtonTooltip
        {
            get => editSaveWorkButtonTooltip;
            set => SetProperty(ref editSaveWorkButtonTooltip, value);
        }
        private string deletesaveworkbuttontext = "";
        public string DeleteSaveWorkButtonText
        {
            get => deletesaveworkbuttontext;
            set => SetProperty(ref deletesaveworkbuttontext, value);
        }
        private string deleteSaveWorkButtonTooltip = "";
        public string DeleteSaveWorkButtonTooltip
        {
            get => deleteSaveWorkButtonTooltip;
            set => SetProperty(ref deleteSaveWorkButtonTooltip, value);
        }

        private string nameresearchlabeltext = "";
        public string NameResearchLabelText
        {
            get => nameresearchlabeltext;
            set => SetProperty(ref nameresearchlabeltext, value);
        }
        private string nameResearchTooltipText = "";
        public string NameResearchTooltipText
        {
            get => nameResearchTooltipText;
            set => SetProperty(ref nameResearchTooltipText, value);
        }
        private string sourcePathFilterText = "";
        public string SourcePathFilterText
        {
            get => sourcePathFilterText;
            set => SetProperty(ref sourcePathFilterText, value);
        }
        private string sourcePathTooltipText = "";
        public string SourcePathTooltipText
        {
            get => sourcePathTooltipText;
            set => SetProperty(ref sourcePathTooltipText, value);
        }
        private string destPathFilterText = "";
        public string DestPathFilterText
        {
            get => destPathFilterText;
            set => SetProperty(ref destPathFilterText, value);
        }
        private string destPathTooltipText = "";
        public string DestPathTooltipText
        {
            get => destPathTooltipText;
            set => SetProperty(ref destPathTooltipText, value);
        }


        private string researchbuttontext = "";
        public string ResearchButtonText
        {
            get => researchbuttontext;
            set => SetProperty(ref researchbuttontext, value);
        }
        private string researchTooltip = "";
        public string ResearchTooltip
        {
            get => researchTooltip;
            set => SetProperty(ref researchTooltip, value);
        }
        private string moreoptionlabeltext = "";
        public string MoreOptionLabelText
        {
            get => moreoptionlabeltext;
            set => SetProperty(ref moreoptionlabeltext, value);
        }

        private string headerNumberText = "";
        public string HeaderNumberText
        {
            get => headerNumberText;
            set => SetProperty(ref headerNumberText, value);
        }
        private string headerNameText = "";
        public string HeaderNameText
        {
            get => headerNameText;
            set => SetProperty(ref headerNameText, value);
        }
        private string headerSourcePathText = "";
        public string HeaderSourcePathText
        {
            get => headerSourcePathText;
            set => SetProperty(ref headerSourcePathText, value);
        }
        private string headerDestPathText = "";
        public string HeaderDestPathText
        {
            get => headerDestPathText;
            set => SetProperty(ref headerDestPathText, value);
        }
        private string headerTypeText = "";
        public string HeaderTypeText
        {
            get => headerTypeText;
            set => SetProperty(ref headerTypeText, value);
        }

        private string tooltipDoubleClick = "";
        public string TooltipDoubleClick
        {
            get => tooltipDoubleClick;
            set => SetProperty(ref tooltipDoubleClick, value);
        }
        #endregion

        // Services
        private Action? toDoWhenModificationOccurs = null;

        // Commands
        public ICommand AddSaveWorkCommand { get; set; }
        public ICommand DeleteSaveWorkCommand { get; set; }
        public ICommand EditSaveWorkCommand { get; set; }
        public ICommand ResearchCommand { get; set; }

        #region Initialisation
        // Initialisation
        public SaveWorkHandlerTabViewModel()
        {
            // We initialize the commands
            ResearchCommand = new RelayCommand(Search, CanSearch);
            AddSaveWorkCommand = new RelayCommand(AddSaveWork, CanAddSaveWork);
            DeleteSaveWorkCommand = new RelayCommand(DeleteSaveWork, CanDeleteSaveWork);
            EditSaveWorkCommand = new RelayCommand(EditSaveWork, CanEditSaveWork);

            // We initialize the services
            toDoWhenModificationOccurs = () => Search(null);
            OnTranslationUpdatedFunction();

            // We start the search with no filter by default
            Search(null);
        }

        protected override void OnTranslationUpdatedFunction()
        {
            // We set the texts
            AddSaveWorkButtonText = Translator.GetWordFromTranslation("add-save-work-button-text");
            AddSaveWorkButtonTooltip = Translator.GetWordFromTranslation("add-save-work-button-tooltip");
            EditSaveWorkButtonText = Translator.GetWordFromTranslation("edit-save-work-button-text");
            EditSaveWorkButtonTooltip = Translator.GetWordFromTranslation("edit-save-work-button-tooltip");
            DeleteSaveWorkButtonText = Translator.GetWordFromTranslation("delete-save-work-button-text");
            DeleteSaveWorkButtonTooltip = Translator.GetWordFromTranslation("delete-save-work-button-tooltip");
            ResearchButtonText = Translator.GetWordFromTranslation("research-button-text");
            ResearchTooltip = Translator.GetWordFromTranslation("research-button-tooltip");
            MoreOptionLabelText = Translator.GetWordFromTranslation("more-option-label-text");

            DestPathFilterText = Translator.GetWordFromTranslation("dest-path-label-text");
            DestPathTooltipText = Translator.GetWordFromTranslation("dest-path-label-tooltip");
            SourcePathFilterText = Translator.GetWordFromTranslation("source-path-label-text");
            sourcePathTooltipText = Translator.GetWordFromTranslation("source-path-label-tooltip");
            NameResearchLabelText = Translator.GetWordFromTranslation("name-research-label-text");
            NameResearchTooltipText = Translator.GetWordFromTranslation("name-research-label-tooltip");

            HeaderNumberText = Translator.GetWordFromTranslation("number-label-text");
            HeaderNameText = Translator.GetWordFromTranslation("name-research-label-text");
            HeaderSourcePathText = Translator.GetWordFromTranslation("source-path-label-text");
            HeaderDestPathText = Translator.GetWordFromTranslation("dest-path-label-text");
            HeaderTypeText = Translator.GetWordFromTranslation("type-label-text");
        }
        #endregion



        #region Search Functions
        private bool CanSearch(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING;
        }

        private void Search(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            Task.Run(SearchAsync);
        }

        private async Task SearchAsync()
        {
            try
            {
                var resultFromGetSavedWork = Kernel.Operations.SaveWorks.SaveWorkHandler.GetSavedWorks();
                if (!resultFromGetSavedWork.Success) { throw new Exception(resultFromGetSavedWork.Error); }
                List<SaveWork> allSaveWorks = resultFromGetSavedWork.Data; 

                if (allSaveWorks.Count > 0)
                {
                    SaveWorks = allSaveWorks.Where(sw => sw.Name.Contains(NameSearchText) && sw.SourcePath.Contains(SourcePathFilter) && sw.DestPath.Contains(DestPathFilter)).ToObservableCollection();
                }
                else
                {
                    SaveWorks = new ObservableCollection<SaveWork>();
                }
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(Translator.GetWordFromTranslation("search-function-error"), ex.Message);
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(errorMessage);
            }
            finally
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
                });
            }
        }
        #endregion

        #region Navigation
        protected override void OnTabChanged(TabIndexMap tabIndex)
        {
            if(tabIndex != TabIndexMap.SaveWorkHandler)
            {
                CloseWindows();
            }
        }
        protected override void CloseWindows()
        {
            foreach (SaveWorkHandlerEditWindow window in Application.Current.Windows.OfType<SaveWorkHandlerEditWindow>())
            {
                window.Close();
            }
            foreach (SaveWorkHandlerAddWindow window in Application.Current.Windows.OfType<SaveWorkHandlerAddWindow>())
            {
                window.Close();
            }
        }
        #endregion

        #region Add Function
        private bool CanAddSaveWork(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING;
        }

        private void AddSaveWork(object obj)
        {
            // On ferme toutes les fenêtres existantes
            foreach (SaveWorkHandlerAddWindow window in Application.Current.Windows.OfType<SaveWorkHandlerAddWindow>())
            {
                window.Close();
            }
            // On ouvre la fenêtre d'ajout d'une pièce
            SaveWorkHandlerAddWindow add_piece = new SaveWorkHandlerAddWindow(toDoWhenModificationOccurs);
            add_piece.Show();
        }
        #endregion

        #region Edit function
        private bool CanEditSaveWork(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && SelectedSaveWork != null;
        }

        private void EditSaveWork(object obj)
        {
            // On ferme toutes les fenêtres existantes
            foreach (SaveWorkHandlerEditWindow window in Application.Current.Windows.OfType<SaveWorkHandlerEditWindow>())
            {
                window.Close();
            }
            // On ouvre la fenêtre d'ajout d'une pièce
            SaveWorkHandlerEditWindow edit_piece = new SaveWorkHandlerEditWindow(SelectedSaveWork.Number, toDoWhenModificationOccurs);
            edit_piece.Show();
        }
        #endregion

        #region Delete function
        private bool CanDeleteSaveWork(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && SelectedSaveWork != null;
        }

        private void DeleteSaveWork(object obj)
        {
            try
            {
                // We open the message box to ask the user if he's sure he wants to delete it
                if (MessageBoxHandler.ConfirmationDialog(string.Format(Translator.GetWordFromTranslation("delete-save-confirm-user"), SelectedSaveWork.Name), Translator.GetWordFromTranslation("delete-save-confirm-user-title")))
                {
                    SaveWorkDeletor saveWorkDeletor = new SaveWorkDeletor();
                    ResultWithStatus resultFromDelete = saveWorkDeletor.LaunchOperation(SelectedSaveWork);
                    if(!resultFromDelete.Success) { throw new Exception(resultFromDelete.Error); }

                    // We refresh the datagrid
                    Search(obj);
                }
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(Translator.GetWordFromTranslation("delete-save-error-user"), ex.Message);
                MessageBoxHandler.ErrorDialog(errorMessage);
            }
        }
        #endregion

    }
}
