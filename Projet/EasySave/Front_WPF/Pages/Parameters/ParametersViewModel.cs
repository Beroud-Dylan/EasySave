using Front_WPF.Logics;
using Front_WPF.Logics.Classes;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using Graphics.Logics.Classes.Extensions;
using Kernel.Settings;
using Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Xceed.Wpf.Toolkit.Primitives;

namespace Front_WPF.Pages.Parameters
{
    public class ParametersViewModel : ViewModel
    {
        #region Variables
        private ObservableCollection<string> possibleLanguages = new ObservableCollection<string>();
        public ObservableCollection<string> PossibleLanguages
        {
            get => possibleLanguages;
            set => SetProperty(ref possibleLanguages, value);
        }

        private ObservableCollection<LogFormat> possibleLogFormats = new ObservableCollection<LogFormat>();
        public ObservableCollection<LogFormat> PossibleLogFormats
        {
            get => possibleLogFormats;
            set => SetProperty(ref possibleLogFormats, value);
        }

        private int maxfilesizevalue = 0;
        public int MaxFileSizeValue
        {
            get => maxfilesizevalue;
            set => SetProperty(ref maxfilesizevalue, value);
        }

        private int initialMaxFileSizeValue;
        private string initialLanguage = "en";
        private LogFormat initialLogFormat = LogFormat.JSON;
        private List<SoftwareDisplayClass> initialSoftwareList = new List<SoftwareDisplayClass>();
        private List<EncryptedExtentionDisplayClass> initialEncryptedExtentionList = new List<EncryptedExtentionDisplayClass>();
        private List<PrioritizedExtentionDisplayClass> initialPrioritizedExtentionList = new List<PrioritizedExtentionDisplayClass>();

        private string selectedLanguage = "en";
        public string SelectedLanguage
        {
            get => selectedLanguage;
            set => SetProperty(ref selectedLanguage, value);
        }

        private LogFormat selectedLogFormat = LogFormat.JSON;
        public LogFormat SelectedLogFormat
        {
            get => selectedLogFormat;
            set => SetProperty(ref selectedLogFormat, value);
        }

        private string languageLabelText;
        public string LanguageLabelText
        {
            get => languageLabelText;
            set => SetProperty(ref languageLabelText, value);
        }

        private string pageTitle;
        public string PageTitle
        {
            get => pageTitle;
            set => SetProperty(ref pageTitle, value);
        }
        private string setButtonText;
        public string SetButtonText
        {
            get => setButtonText;
            set => SetProperty(ref setButtonText, value);
        }
        private string cancelButtonText;
        public string CancelButtonText
        {
            get => cancelButtonText;
            set => SetProperty(ref cancelButtonText, value);
        }

        private string maxfilesizelabel = "";
        public string MaxFileSizeLabel
        {
            get => maxfilesizelabel;
            set => SetProperty(ref maxfilesizelabel, value);
        }

        private string listsoftwarelabel = "";
        public string ListSoftwareLabel
        {
            get => listsoftwarelabel;
            set => SetProperty(ref listsoftwarelabel, value);
        }

        private string addbuttontext = "";
        public string AddButtonText
        {
            get => addbuttontext;
            set => SetProperty(ref addbuttontext, value);
        }

        private string logTypeLabelText = "";
        public string LogTypeLabelText
        {
            get => logTypeLabelText;
            set => SetProperty(ref logTypeLabelText, value);
        }

        private string listEncryptedExtentionLabel = "";
        public string ListEncryptedExtentionLabel
        {
            get => listEncryptedExtentionLabel;
            set => SetProperty(ref listEncryptedExtentionLabel, value);
        }

        private string listPrioritizedExtentionLabel = "";
        public string ListPrioritizedExtentionLabel
        {
            get => listPrioritizedExtentionLabel;
            set => SetProperty(ref listPrioritizedExtentionLabel, value);
        }

        private ObservableCollection<SoftwareDisplayClass> softwaredisplaylist = new ObservableCollection<SoftwareDisplayClass>();
        public ObservableCollection<SoftwareDisplayClass> SoftwareDisplayList
        {
            get => softwaredisplaylist;
            set => SetProperty(ref softwaredisplaylist, value);
        }

        private ObservableCollection<EncryptedExtentionDisplayClass> encryptedExtentionDisplayList = new ObservableCollection<EncryptedExtentionDisplayClass>();
        public ObservableCollection<EncryptedExtentionDisplayClass> EncryptedExtentionDisplayList
        {
            get => encryptedExtentionDisplayList;
            set => SetProperty(ref encryptedExtentionDisplayList, value);
        }

        private ObservableCollection<PrioritizedExtentionDisplayClass> prioritizedExtentionDisplayList = new ObservableCollection<PrioritizedExtentionDisplayClass>();
        public ObservableCollection<PrioritizedExtentionDisplayClass> PrioritizedExtentionDisplayList
        {
            get => prioritizedExtentionDisplayList;
            set => SetProperty(ref prioritizedExtentionDisplayList, value);
        }
        #endregion

        #region Command
        public ICommand SetCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand AddSoftwareCommand { get; set; }
        public ICommand AddEncryptedExtentionCommand { get; set; }
        public ICommand AddPrioritizedExtentionCommand { get; set; }

        #endregion

        public ParametersViewModel()
        {
            // We set the commands
            SetCommand = new RelayCommand(Set, CanSet);
            CancelCommand = new RelayCommand(Cancel, CanCancel);
            AddSoftwareCommand = new RelayCommand(AddSoftware, CanAdd);
            AddEncryptedExtentionCommand = new RelayCommand(AddEncryptedExtention, CanAdd);
            AddPrioritizedExtentionCommand = new RelayCommand(AddPrioritizedExtention, CanAdd);
            // We initialize the values
            Init();
        }

        /// <summary>
        /// Function used to initialize the view model.
        /// </summary>
        private void Init()
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            Task.Run(InitAsync);
        }
        private async Task InitAsync()
        {
            try
            {
                List<string> tempSoftware = AppSettings.Settings.CustomCompanySoftware;
                List<string> tempEncryptedExtention = AppSettings.Settings.EncryptedExtention;
                List<string> tempPrioritizedExtention = AppSettings.Settings.PrioritizedExtention;

                var resultFromGetPossibleLanguages = Translator.GetPossibleLanguages();
                if (!resultFromGetPossibleLanguages.Success) { throw new Exception(resultFromGetPossibleLanguages.Error); }

                List<SoftwareDisplayClass> SoftwareList = new List<SoftwareDisplayClass>();
                if (tempSoftware.Count() > 0)
                {
                    foreach (var software in tempSoftware)
                    {
                        SoftwareList.Add(new SoftwareDisplayClass(software, DeleteSoftware));
                        initialSoftwareList.Add(new SoftwareDisplayClass(software, DeleteSoftware));
                    }
                }

                List<EncryptedExtentionDisplayClass> EncryptedExtentionList = new List<EncryptedExtentionDisplayClass>();
                if (tempEncryptedExtention.Count() > 0)
                {
                    foreach (var extention in tempEncryptedExtention)
                    {
                        EncryptedExtentionList.Add(new EncryptedExtentionDisplayClass(extention, DeleteEncryptedExtention));
                        initialEncryptedExtentionList.Add(new EncryptedExtentionDisplayClass(extention, DeleteEncryptedExtention));
                    }
                }

                List<PrioritizedExtentionDisplayClass> PrioritizedExtentionList = new List<PrioritizedExtentionDisplayClass>();
                if (tempPrioritizedExtention.Count() > 0)
                {
                    foreach (var extention in tempPrioritizedExtention)
                    {
                        PrioritizedExtentionList.Add(new PrioritizedExtentionDisplayClass(extention, DeletePriroritizedExtention));
                        initialPrioritizedExtentionList.Add(new PrioritizedExtentionDisplayClass(extention, DeletePriroritizedExtention));
                    }
                }

                MaxFileSizeValue = AppSettings.Settings.MaxSimultaneouFileSize;
                initialMaxFileSizeValue = MaxFileSizeValue;

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    foreach (LogFormat entry in Enum.GetValues(typeof(LogFormat)))
                    {
                        PossibleLogFormats.Add(entry);
                    }

                    SelectedLogFormat = AppSettings.Settings.LogFormat;
                    initialLogFormat = SelectedLogFormat;

                    PossibleLanguages = resultFromGetPossibleLanguages.Data.ToObservableCollection();
                    SoftwareDisplayList = SoftwareList.ToObservableCollection();
                    EncryptedExtentionDisplayList = EncryptedExtentionList.ToObservableCollection();
                    PrioritizedExtentionDisplayList = PrioritizedExtentionList.ToObservableCollection();
                    OnTranslationUpdatedFunction();
                });
            }
            catch (Exception ex)
            {
                await MessageBoxHandler.ErrorDialogAsync(ex.Message, Translator.GetWordFromTranslation("parameters-init-error"));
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
            // We set the language
            SelectedLanguage = Translator.GetWordFromTranslation("translator-this-language");
            initialLanguage = SelectedLanguage;
            

            // We set the texts
            LanguageLabelText = Translator.GetWordFromTranslation("parameters-language-label-text");
            LogTypeLabelText = Translator.GetWordFromTranslation("parameters-log-type-label-text");
            PageTitle = Translator.GetWordFromTranslation("main-window-parameters-tab-name");
            SetButtonText = Translator.GetWordFromTranslation("parameters-set-button-text");
            CancelButtonText = Translator.GetWordFromTranslation("parameters-cancel-button-text");
            MaxFileSizeLabel = Translator.GetWordFromTranslation("parameters-max-file-size-label");
            AddButtonText = Translator.GetWordFromTranslation("parameters-add-button-text");
            ListSoftwareLabel = Translator.GetWordFromTranslation("parameters-list-software-label");
            ListEncryptedExtentionLabel = Translator.GetWordFromTranslation("parameters-list-encrypted-extention-label");
            ListPrioritizedExtentionLabel = Translator.GetWordFromTranslation("parameters-list-prioritized-extention-label");
        }

        #region Update
        private bool HasChanged()
        {
            return SelectedLanguage != initialLanguage || MaxFileSizeValue != initialMaxFileSizeValue || SelectedLogFormat != initialLogFormat;
        }
        private bool CompareList()
        {
            return !SoftwareDisplayList.SequenceEqual(initialSoftwareList) || !EncryptedExtentionDisplayList.SequenceEqual(initialEncryptedExtentionList) || !PrioritizedExtentionDisplayList.SequenceEqual(initialPrioritizedExtentionList);
        }

        private bool CanSet(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && (HasChanged() || CompareList());
        }
        private bool CanCancel(object obj)  
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && (HasChanged() || CompareList());
        }

        private void Cancel(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            Task.Run(CancelAsync);
        }
        private async Task CancelAsync()
        {
            try
            {
                SelectedLanguage = initialLanguage;
                SelectedLogFormat = initialLogFormat;
                MaxFileSizeValue = initialMaxFileSizeValue;

                List<SoftwareDisplayClass> SoftwareList = new List<SoftwareDisplayClass>();
                if (initialSoftwareList.Count() > 0)
                {
                    foreach (var software in initialSoftwareList)
                    {
                        SoftwareList.Add(new SoftwareDisplayClass(software.Name, DeleteSoftware));
                    }
                }
                List<EncryptedExtentionDisplayClass> EncryptedExtentionList = new List<EncryptedExtentionDisplayClass>();
                if (initialEncryptedExtentionList.Count() > 0)
                {
                    foreach (var extention in initialEncryptedExtentionList)
                    {
                        EncryptedExtentionList.Add(new EncryptedExtentionDisplayClass(extention.Extention, DeleteEncryptedExtention));
                    }
                }
                List<PrioritizedExtentionDisplayClass> PrioritizedExtentionList = new List<PrioritizedExtentionDisplayClass>();
                if (initialPrioritizedExtentionList.Count() > 0)
                {
                    foreach (var extention in initialPrioritizedExtentionList)
                    {
                        PrioritizedExtentionList.Add(new PrioritizedExtentionDisplayClass(extention.Extention, DeletePriroritizedExtention));
                    }
                }

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    SoftwareDisplayList = SoftwareList.ToObservableCollection();
                    EncryptedExtentionDisplayList = EncryptedExtentionList.ToObservableCollection();
                    PrioritizedExtentionDisplayList = PrioritizedExtentionList.ToObservableCollection();
                });
                
            }
            catch (Exception ex)
            {
                await MessageBoxHandler.ErrorDialogAsync(ex.Message, Translator.GetWordFromTranslation("parameters-cancel-error"));
            }
            finally
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
                });
            }
        }

        /// <summary>
        /// Function used to apply the modification of the parameters.
        /// </summary>
        private void Set(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            Task.Run(SetAsync);
        }
        private async Task SetAsync()
        {
            try
            {
                List<string> saveSoftwareList = new List<string>();
                List<string> saveEncryptedExtentionList = new List<string>();
                List<string> savePrioritizedExtentionList = new List<string>();

                // We try to set the language
                var resultFromSetSettings = AppSettings.SetAppLanguage(SelectedLanguage);
                if (!resultFromSetSettings.Success) { throw new Exception(resultFromSetSettings.Error); }

                resultFromSetSettings = AppSettings.SetLogFormat(SelectedLogFormat);
                if (!resultFromSetSettings.Success) { throw new Exception(resultFromSetSettings.Error); }

                resultFromSetSettings = AppSettings.SetMaximumSimultaneousFileSize(MaxFileSizeValue);
                if (!resultFromSetSettings.Success) { throw new Exception(resultFromSetSettings.Error); }
                foreach (var item in SoftwareDisplayList)
                {
                    saveSoftwareList.Add(item.Name);
                }

                resultFromSetSettings = AppSettings.SetCustomCompanySoftware(saveSoftwareList);
                if (!resultFromSetSettings.Success) { throw new Exception(resultFromSetSettings.Error); }
                foreach (var item in EncryptedExtentionDisplayList)
                {
                    saveEncryptedExtentionList.Add(item.Extention);
                }

                resultFromSetSettings = AppSettings.SetEncryptedExtentions(saveEncryptedExtentionList);
                if (!resultFromSetSettings.Success) { throw new Exception(resultFromSetSettings.Error); }
                foreach (var item in PrioritizedExtentionDisplayList)
                {
                    savePrioritizedExtentionList.Add(item.Extention);
                }

                resultFromSetSettings = AppSettings.SetPrioritizedExtentions(savePrioritizedExtentionList);
                if (!resultFromSetSettings.Success) { throw new Exception(resultFromSetSettings.Error); }

                // We modify the initial values
                initialLanguage = SelectedLanguage;
                initialLogFormat = SelectedLogFormat;
                initialMaxFileSizeValue = MaxFileSizeValue;

                initialSoftwareList = new List<SoftwareDisplayClass>();
                if (SoftwareDisplayList.Count() > 0)
                {
                    foreach (var software in SoftwareDisplayList)
                    {
                        initialSoftwareList.Add(new SoftwareDisplayClass(software.Name, DeleteSoftware));
                    }
                }
                initialEncryptedExtentionList = new List<EncryptedExtentionDisplayClass>();
                if (EncryptedExtentionDisplayList.Count() > 0)
                {
                    foreach (var extention in EncryptedExtentionDisplayList)
                    {
                        initialEncryptedExtentionList.Add(new EncryptedExtentionDisplayClass(extention.Extention, DeleteEncryptedExtention));
                    }
                }
                initialPrioritizedExtentionList = new List<PrioritizedExtentionDisplayClass>();
                if (PrioritizedExtentionDisplayList.Count() > 0)
                {
                    foreach (var extention in PrioritizedExtentionDisplayList)
                    {
                        initialPrioritizedExtentionList.Add(new PrioritizedExtentionDisplayClass(extention.Extention, DeletePriroritizedExtention));
                    }
                }

                // We notify that it was a success
                await MessageBoxHandler.InformationDialogAsync(Translator.GetWordFromTranslation("parameters-set-sucess-text"), Translator.GetWordFromTranslation("parameters-set-sucess-title"));
            }
            catch(Exception ex)
            {
                await MessageBoxHandler.ErrorDialogAsync(ex.Message, Translator.GetWordFromTranslation("parameters-set-error"));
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

        #region Add

        private bool CanAdd(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING;
        }

        private void AddSoftware(object obj)
        {
            try
            {
                SoftwareDisplayList.Add(new SoftwareDisplayClass(DeleteSoftware));

                string infoMessage = Translator.GetWordFromTranslation("parameters-add-info-message");
                string infoTitle = Translator.GetWordFromTranslation("parameters-add-info-title");
                string logInfoMessage = Translator.GetWordFromTranslation("parameters-add-log-info-message-software");
                MessageBoxHandler.InformationDialog(infoMessage, infoTitle);
                LogHandler.WriteInLog(logInfoMessage, LogLevel.INFORMATION);
            }
            catch (Exception ex)
            {
                string errorMessage = Translator.GetWordFromTranslation("parameters-add-log-error-message-software");
                string errorDialogMessage = Translator.GetWordFromTranslation("parameters-add-error-message");
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(errorDialogMessage);
            }
        }

        private void AddEncryptedExtention(object obj)
        {
            try
            {
                EncryptedExtentionDisplayList.Add(new EncryptedExtentionDisplayClass(DeleteEncryptedExtention));

                string infoMessage = Translator.GetWordFromTranslation("parameters-add-info-message");
                string infoTitle = Translator.GetWordFromTranslation("parameters-add-info-title");
                string logInfoMessage = Translator.GetWordFromTranslation("parameters-add-log-info-message-encrypted-extention");
                MessageBoxHandler.InformationDialog(infoMessage, infoTitle);
                LogHandler.WriteInLog(logInfoMessage, LogLevel.INFORMATION);
            }
            catch (Exception ex)
            {
                string errorMessage = Translator.GetWordFromTranslation("parameters-add-log-error-message-encrypted-extention");
                string errorDialogMessage = Translator.GetWordFromTranslation("parameters-add-error-message");
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(errorDialogMessage);
            }
        }

        private void AddPrioritizedExtention(object obj)
        {
            try
            {
                PrioritizedExtentionDisplayList.Add(new PrioritizedExtentionDisplayClass(DeletePriroritizedExtention));

                string infoMessage = Translator.GetWordFromTranslation("parameters-add-info-message");
                string infoTitle = Translator.GetWordFromTranslation("parameters-add-info-title");
                string logInfoMessage = Translator.GetWordFromTranslation("parameters-add-log-info-message-prioritized-extention");
                MessageBoxHandler.InformationDialog(infoMessage, infoTitle);
                LogHandler.WriteInLog(logInfoMessage, LogLevel.INFORMATION);
            }
            catch (Exception ex)
            {
                string errorMessage = Translator.GetWordFromTranslation("parameters-add-log-error-message-prioritized-extention");
                string errorDialogMessage = Translator.GetWordFromTranslation("parameters-add-error-message");
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(errorDialogMessage);
            }
        }

        #endregion

        #region Delete

        private void DeleteSoftware(SoftwareDisplayClass software)
        {
            try
            {
                SoftwareDisplayList.Remove(software);

                string infoMessage = Translator.GetWordFromTranslation("parameters-delete-info-message");
                string infoTitle = Translator.GetWordFromTranslation("parameters-delete-info-title");
                MessageBoxHandler.InformationDialog(infoMessage, infoTitle);
            }
            catch (Exception ex)
            {
                string errorMessage = Translator.GetWordFromTranslation("parameters-delete-error-message");
                string errorDialogMessage = Translator.GetWordFromTranslation("parameters-delete-error-box-message");
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(errorDialogMessage);
            }
        }

        private void DeleteEncryptedExtention(EncryptedExtentionDisplayClass extention)
        {
            try
            {
                EncryptedExtentionDisplayList.Remove(extention);

                string infoMessage = Translator.GetWordFromTranslation("parameters-delete-info-message");
                string infoTitle = Translator.GetWordFromTranslation("parameters-delete-info-title");
                MessageBoxHandler.InformationDialog(infoMessage, infoTitle);
            }
            catch (Exception ex)
            {
                string errorMessage = Translator.GetWordFromTranslation("parameters-delete-error-message");
                string errorDialogMessage = Translator.GetWordFromTranslation("parameters-delete-error-box-message");
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(errorDialogMessage);
            }
        }

        private void DeletePriroritizedExtention(PrioritizedExtentionDisplayClass extention)
        {
            try
            {
                PrioritizedExtentionDisplayList.Remove(extention);

                string infoMessage = Translator.GetWordFromTranslation("parameters-delete-info-message");
                string infoTitle = Translator.GetWordFromTranslation("parameters-delete-info-title");
                MessageBoxHandler.InformationDialog(infoMessage, infoTitle);
            }
            catch (Exception ex)
            {
                string errorMessage = Translator.GetWordFromTranslation("parameters-delete-error-message");
                string errorDialogMessage = Translator.GetWordFromTranslation("parameters-delete-error-box-message");
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(errorDialogMessage);
            }
        }

        #endregion
    }
}
