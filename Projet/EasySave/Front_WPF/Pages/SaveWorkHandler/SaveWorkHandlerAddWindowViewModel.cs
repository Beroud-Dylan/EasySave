using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Front_WPF.Logics.Classes;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using Graphics.Logics.Classes.Extensions;
using Kernel.Data;
using Microsoft.Win32;
using Services;

namespace Front_WPF.Pages.SaveWorkHandler
{
    public class SaveWorkHandlerAddWindowViewModel : ViewModel
    {
        #region Variables
        private int saveworknumber = 1;
        public int SaveWorkNumber
        {
            get => saveworknumber;
            set => SetProperty(ref saveworknumber, value);
        }

        private string saveworkname = "";
        public string SaveWorkName
        {
            get => saveworkname;
            set => SetProperty(ref saveworkname, value);
        }

        private string sourcefolder = "";
        public string SourceFolder
        {
            get => sourcefolder;
            set => SetProperty(ref sourcefolder, value);
        }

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

        private string selectedsaveworktype = "";
        public string SelectedSaveWorkType
        {
            get => selectedsaveworktype;
            set => SetProperty(ref selectedsaveworktype, value);
        }
        #endregion

        #region Translation Texts
        private string informationLabelText = "";
        public string InformationLabelText
        {
            get => informationLabelText;
            set => SetProperty(ref informationLabelText, value);
        }

        private string returnButtonText = "";
        public string ReturnButtonText
        {
            get => returnButtonText;
            set => SetProperty(ref returnButtonText, value);
        }
        private string addsaveworkbuttontext = "";
        public string AddSaveWorkButtonText
        {
            get => addsaveworkbuttontext;
            set => SetProperty(ref addsaveworkbuttontext, value);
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

        private string pageTitle = "";
        public string PageTitle
        {
            get => pageTitle;
            set => SetProperty(ref pageTitle, value);
        }
        #endregion

        #region Commands
        public ICommand AddSaveWorkCommand { get; set; }
        public ICommand OpenSourceFolderCommand { get; set; }
        public ICommand OpenDestFolderCommand { get; set; }
        public ICommand ReturnMenuCommand { get; set; }
        #endregion

        //Services
        private IWindowService windowService { get; set; }
        private Action? toDoWhenAdd = null;

        #region Initialisation
        public SaveWorkHandlerAddWindowViewModel(WindowService windowService, Action? toDoWhenAdd = null)
        {
            // We initialize the services
            this.windowService = windowService;
            this.toDoWhenAdd = toDoWhenAdd;

            ReturnMenuCommand = new RelayCommand(ReturnMenu);
            OpenSourceFolderCommand = new RelayCommand(OpenSourceFolder, CanOpenSourceFolder);
            OpenDestFolderCommand = new RelayCommand(OpenDestFolder, CanOpenDestFolder);
            AddSaveWorkCommand = new RelayCommand(AddSaveWork, CanAddSaveWork);

            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            Task.Run(InitialSetup);
        }

        private async Task InitialSetup()
        {
            try
            {
                var resultFromAllSaveWorks = Kernel.Operations.SaveWorks.SaveWorkHandler.GetSavedWorks();
                if(!resultFromAllSaveWorks.Success) { throw new Exception(resultFromAllSaveWorks.Error); }

                List<string> saveTypesAsString = new List<string>();
                foreach (var type in Enum.GetValues(typeof(SaveType)))
                {
                    SaveType temp = (SaveType)type;
                    saveTypesAsString.Add(EnumToStringConvertor.ToCustomString(temp));
                }

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    if (resultFromAllSaveWorks.Data.Any())
                    {
                        SaveWorkNumber = resultFromAllSaveWorks.Data.Select(x => x.Number).Max() + 1;
                    }
                    else
                    {
                        SaveWorkNumber = 1;
                    }

                    AllSaveWorkTypes = saveTypesAsString.ToObservableCollection();
                    OnTranslationUpdatedFunction();
                });
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(Translator.GetWordFromTranslation("save-work-add-error-init"), ex.Message);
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
        protected override void OnTranslationUpdatedFunction()
        {
            InformationLabelText = Translator.GetWordFromTranslation("save-work-add-information-label-text");
            ReturnButtonText = Translator.GetWordFromTranslation("return-button-label-text");
            AddSaveWorkButtonText = Translator.GetWordFromTranslation("add-save-work-button-text");

            HeaderNumberText = Translator.GetWordFromTranslation("number-label-text");
            HeaderNameText = Translator.GetWordFromTranslation("name-research-label-text");
            HeaderSourcePathText = Translator.GetWordFromTranslation("source-path-label-text");
            HeaderDestPathText = Translator.GetWordFromTranslation("dest-path-label-text");
            HeaderTypeText = Translator.GetWordFromTranslation("type-label-text");

            PageTitle = Translator.GetWordFromTranslation("save-work-add-page-title");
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

        #region Add Function
        private bool CanAddSaveWork(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && !string.IsNullOrEmpty(SaveWorkName) && !string.IsNullOrEmpty(SourceFolder) && !string.IsNullOrEmpty(DestinationFolder) && !string.IsNullOrEmpty(SelectedSaveWorkType);
        }

        private void AddSaveWork(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            Task.Run(AddSaveWorkAsync);
        }
        private async Task AddSaveWorkAsync()
        {
            try
            {
                var resultFromAllSaveWorks = Kernel.Operations.SaveWorks.SaveWorkHandler.GetSavedWorks();
                if (!resultFromAllSaveWorks.Success) { throw new Exception(resultFromAllSaveWorks.Error); }

                // If it already contains it
                if(resultFromAllSaveWorks.Data.Any() && resultFromAllSaveWorks.Data.Select(x => x.Number).Contains(SaveWorkNumber))
                {
                    throw new Exception(Translator.GetWordFromTranslation("save-work-add-error-add-already-exists"));
                }

                // We create the save work
                Kernel.Operations.SaveWorks.SaveWorkCreator saveWorkCreator = new Kernel.Operations.SaveWorks.SaveWorkCreator();
                SaveWork work = new SaveWork()
                {
                    Number = SaveWorkNumber,
                    Name = SaveWorkName,
                    SourcePath = SourceFolder,
                    DestPath = DestinationFolder,
                    Type = EnumToStringConvertor.StringToEnum(SelectedSaveWorkType),
                };

                // We launch the save operation
                var resultFromCreation = saveWorkCreator.LaunchOperation(work);
                if (!resultFromCreation.Success) { throw new Exception(resultFromCreation.Error); }

                await MessageBoxHandler.InformationDialogAsync(Translator.GetWordFromTranslation("save-work-add-success"), "Information");
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    toDoWhenAdd?.Invoke();
                    ReturnMenu(null);
                });
            }
            catch(Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("save-work-add-error-add", ex.Message));
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(error);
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
    }
}
