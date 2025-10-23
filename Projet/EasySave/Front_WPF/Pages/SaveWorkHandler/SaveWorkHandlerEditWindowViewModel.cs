using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Front_WPF.Logics.Classes;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using Kernel.Data;
using Microsoft.Win32;
using Services;

namespace Front_WPF.Pages.SaveWorkHandler
{
    internal class SaveWorkHandlerEditWindowViewModel : ViewModel
    {
        #region Setup
        private int initialSaveWorkNumber;
        private int saveworknumber;
        public int SaveWorkNumber
        {
            get => saveworknumber;
            set => SetProperty(ref saveworknumber, value);
        }

        private string initialSaveWorkName;
        private string saveworkname;
        public string SaveWorkName
        {
            get => saveworkname;
            set => SetProperty(ref saveworkname, value);
        }

        private string initialSourceFolder;
        private string sourcefolder = "";
        public string SourceFolder
        {
            get => sourcefolder;
            set => SetProperty(ref sourcefolder, value);
        }

        private string initialDestinationFolder;
        private string destinationfolder = "";
        public string DestinationFolder
        {
            get => destinationfolder;
            set => SetProperty(ref destinationfolder, value);
        }

        private ObservableCollection<string> allsaveworktypes = new ObservableCollection<string>();
        public ObservableCollection<string> AllSaveWorkTypes
        {
            get => allsaveworktypes;
            set => SetProperty(ref allsaveworktypes, value);
        }

        private string initialSaveWorkType;
        private string selectedsaveworktype;
        public string SelectedSaveWorkType
        {
            get => selectedsaveworktype;
            set => SetProperty(ref selectedsaveworktype, value);
        }

        private string numberlabel;
        public string NumberLabel
        {
            get => numberlabel;
            set => SetProperty(ref numberlabel, value);
        }

        private string namelabel;
        public string NameLabel
        {
            get => namelabel;
            set => SetProperty(ref namelabel, value);
        }

        private string sourcelabel;
        public string SourceLabel
        {
            get => sourcelabel;
            set => SetProperty(ref sourcelabel, value);
        }

        private string destinationlabel;
        public string DestinationLabel
        {
            get => destinationlabel;
            set => SetProperty(ref destinationlabel, value);
        }

        private string typelabel;
        public string TypeLabel
        {
            get => typelabel;
            set => SetProperty(ref typelabel, value);
        }

        private string editsavebuttontext;
        public string EditSaveButtonText
        {
            get => editsavebuttontext;
            set => SetProperty(ref editsavebuttontext, value);
        }

        private string closewindowbuttontext;
        public string CloseWindowButtonText
        {
            get => closewindowbuttontext;
            set => SetProperty(ref closewindowbuttontext, value);
        }

        private string informationLabelText = "";
        public string InformationLabelText
        {
            get => informationLabelText;
            set => SetProperty(ref informationLabelText, value);
        }
        private string pageTitle = "";
        public string PageTitle
        {
            get => pageTitle;
            set => SetProperty(ref pageTitle, value);
        }

        //Commands
        public ICommand EditSaveWorkCommand { get; set; }
        public ICommand ReturnMenuCommand { get; set; }
        public ICommand OpenSourceFolderCommand { get; set; }
        public ICommand OpenDestFolderCommand { get; set; }

        //Services
        private IWindowService windowService { get; set; }
        private Action? toDoWhenEdit = null;
        #endregion



        #region Initialisation
        public SaveWorkHandlerEditWindowViewModel(WindowService windowService, int selectedSaveWorkNumber, Action? toDoWhenEdit = null)
        {
            // We initialise the services
            this.windowService = windowService;
            this.toDoWhenEdit = toDoWhenEdit;

            SaveWork selectedSaveWork = Kernel.Operations.SaveWorks.SaveWorkHandler.GetSaveWorkByNumber(selectedSaveWorkNumber).Data;

            ReturnMenuCommand = new RelayCommand(ReturnMenu);
            EditSaveWorkCommand = new RelayCommand(EditSaveWork, CanEditSaveWork);
            OpenSourceFolderCommand = new RelayCommand(OpenSourceFolder, CanOpenSourceFolder);
            OpenDestFolderCommand = new RelayCommand(OpenDestFolder, CanOpenDestFolder);

            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            Task.Run(InitialSetup);

            SaveWorkNumber = selectedSaveWork.Number;
            initialSaveWorkNumber = SaveWorkNumber;

            SaveWorkName = selectedSaveWork.Name;
            initialSaveWorkName = SaveWorkName;

            SourceFolder = selectedSaveWork.SourcePath;
            initialSourceFolder = SourceFolder;

            DestinationFolder = selectedSaveWork.DestPath;
            initialDestinationFolder = DestinationFolder;

            SelectedSaveWorkType = EnumToStringConvertor.ToCustomString(selectedSaveWork.Type);
            initialSaveWorkType = SelectedSaveWorkType;
            OnTranslationUpdatedFunction();
        }

        private async Task InitialSetup()
        {
            try
            {
                foreach (var type in Enum.GetValues(typeof(SaveType)))
                {
                    SaveType temp = (SaveType)type;
                    AllSaveWorkTypes.Add(EnumToStringConvertor.ToCustomString(temp));
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Erreur lors de l'initialisation de la page";
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
            }
            finally
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
                });
            }
        }

        protected override void OnTranslationUpdatedFunction()
        {
            NumberLabel = Translator.GetWordFromTranslation("edit-save-window-number-label");
            NameLabel = Translator.GetWordFromTranslation("edit-save-window-name-label");
            SourceLabel = Translator.GetWordFromTranslation("edit-save-window-source-folder-label");
            DestinationLabel = Translator.GetWordFromTranslation("edit-save-window-destination-folder-label");
            TypeLabel = Translator.GetWordFromTranslation("edit-save-window-save-type-label");
            EditSaveButtonText = Translator.GetWordFromTranslation("edit-save-window-edit-save-button-label");
            CloseWindowButtonText = Translator.GetWordFromTranslation("edit-save-window-close-button-label");
            InformationLabelText = Translator.GetWordFromTranslation("save-work-add-information-label-text");
            PageTitle = Translator.GetWordFromTranslation("save-work-edit-page-title");
        }

        #endregion

        #region Edit Function
        private bool HasChanged()
        {
            return SaveWorkNumber != initialSaveWorkNumber || SaveWorkName != initialSaveWorkName || SourceFolder != initialSourceFolder || DestinationFolder != initialDestinationFolder || SelectedSaveWorkType != initialSaveWorkType;
        }
        private bool CanEditSaveWork(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && HasChanged()
                && !string.IsNullOrEmpty(SaveWorkName) && !string.IsNullOrEmpty(SourceFolder) && !string.IsNullOrEmpty(DestinationFolder) && !string.IsNullOrEmpty(SelectedSaveWorkType);
        }

        private void EditSaveWork(object obj)
        {
            try
            {
                SaveWork work = new SaveWork()
                {
                    Number = SaveWorkNumber,
                    Name = SaveWorkName,
                    SourcePath = SourceFolder,
                    DestPath = DestinationFolder,
                    Type = EnumToStringConvertor.StringToEnum(SelectedSaveWorkType),
                };

                ResultWithStatus result = Kernel.Operations.SaveWorks.SaveWorkHandler.SetSaveWork(work);

                if(!result.Success)
                {
                    throw new Exception(result.Error);
                }

                string successMessage = string.Format(Translator.GetWordFromTranslation("edit-save-function-success"), work.Name);
                string messageBoxTitle = Translator.GetWordFromTranslation("edit-save-function-info-box-title");
                MessageBoxHandler.InformationDialog(successMessage, messageBoxTitle);

                toDoWhenEdit?.Invoke();
                ReturnMenu(null);
            }
            catch(Exception ex)
            {
                string errorMessage = string.Format(Translator.GetWordFromTranslation("edit-save-function-error"), ex);
                string messageBoxTitle = Translator.GetWordFromTranslation("edit-save-function-error-box-title");
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(errorMessage, messageBoxTitle);
            }
        }

        #endregion

        #region Return Function

        private void ReturnMenu(object obj)
        {
            if (obj != this)
            {
                windowService.Close();
            }
        }

        #endregion

        #region Navigation
        private string GetFolderFrom()
        {
            var dialog = new OpenFileDialog
            {
                CheckFileExists = false,
                ValidateNames = false,
                FileName = Translator.GetWordFromTranslation("save-work-select-folder")
            };

            if (dialog.ShowDialog() == true)
            {
                return System.IO.Path.GetDirectoryName(dialog.FileName);
            }
            return "";
        }

        private bool CanOpenDestFolder(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING;
        }
        private void OpenDestFolder(object obj)
        {
            DestinationFolder = GetFolderFrom();
        }

        private bool CanOpenSourceFolder(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING;
        }
        private void OpenSourceFolder(object obj)
        {
            SourceFolder = GetFolderFrom();
        }
        #endregion

    }
}
