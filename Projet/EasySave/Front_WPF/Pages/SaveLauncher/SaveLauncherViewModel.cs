using Front_WPF.Logics;
using Front_WPF.Logics.Classes;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using Graphics.Logics.Classes.Extensions;
using Kernel.Data;
using Kernel.Operations;
using Kernel.State;
using Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace Front_WPF.Pages.SaveLauncher
{
    public class SaveLauncherViewModel : ViewModel
    {
        #region Variables
        private string nameFilter = "";
        public string NameFilter
        {
            get => nameFilter; 
            set => SetProperty(ref nameFilter, value);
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

        private ObservableCollection<SaveWork> existingSaveWorks = new ObservableCollection<SaveWork>();
        public ObservableCollection<SaveWork> ExistingSaveWorks
        {
            get => existingSaveWorks;
            set => SetProperty(ref existingSaveWorks, value);
        }
        private ObservableCollection<SaveWork> selectedExistingSaveWorks = new ObservableCollection<SaveWork>();
        public ObservableCollection<SaveWork> SelectedExistingSaveWorks
        {
            get => selectedExistingSaveWorks;
            set => SetProperty(ref selectedExistingSaveWorks, value);
        }

        private ObservableCollection<SaveWork> toSaveList = new ObservableCollection<SaveWork>();
        public ObservableCollection<SaveWork> ToSaveList
        {
            get => toSaveList;
            set => SetProperty(ref toSaveList, value);
        }
        #endregion

        #region Translatable Texts
        private string nameFilterText = "";
        public string NameFilterText
        {
            get => nameFilterText;
            set => SetProperty(ref nameFilterText, value);
        }

        private string sourcePathFilterText = "";
        public string SourcePathFilterText
        {
            get => sourcePathFilterText;
            set => SetProperty(ref sourcePathFilterText, value);
        }

        private string destPathFilterText = "";
        public string DestPathFilterText
        {
            get => destPathFilterText;
            set => SetProperty(ref destPathFilterText, value);
        }

        private string contentResearchCommand = "";
        public string ContentResearchCommand
        {
            get => contentResearchCommand;
            set => SetProperty(ref contentResearchCommand, value);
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

        private string transferButtonText = "";
        public string TransferButtonText
        {
            get => transferButtonText;
            set => SetProperty(ref transferButtonText, value);
        }

        private string resetButtonText = "";
        public string ResetButtonText
        {
            get => resetButtonText;
            set => SetProperty(ref resetButtonText, value);
        }
        private string applyButtonText = "";
        public string ApplyButtonText
        {
            get => applyButtonText;
            set => SetProperty(ref applyButtonText, value);
        }

        private string labelExistingDatagridText = "";
        public string LabelExistingDatagridText
        {
            get => labelExistingDatagridText;
            set => SetProperty(ref labelExistingDatagridText, value);
        }
        private string labelApplyDatagridText = "";
        public string LabelApplyDatagridText
        {
            get => labelApplyDatagridText;
            set => SetProperty(ref labelApplyDatagridText, value);
        }

        private string loadingSaveLabelText = "";
        public string LoadingSaveLabelText
        {
            get => loadingSaveLabelText;
            set => SetProperty(ref loadingSaveLabelText, value);
        }
        #endregion

        #region Commands
        public ICommand ResearchCommand { get; set; }
        public ICommand TransferCommand { get; set; }

        public ICommand ResetCommand { get; set; }
        public ICommand ApplyCommand { get; set; }
        #endregion

        public SaveLauncherViewModel()
        {
            // We initialize the command
            ResearchCommand = new RelayCommand(Research, CanResearch);
            TransferCommand = new RelayCommand(Tranfert, CanTransfert);
            ResetCommand = new RelayCommand(Reset, CanReset);
            ApplyCommand = new RelayCommand(Apply, CanApply);

            // We initialize the variables
            OnTranslationUpdatedFunction();
            Research(null);

            StateHandler.OnFinished += OnSaveFinished;
            StateHandler.OnCanceled += OnSaveCanceled;
        }

        protected override void OnTranslationUpdatedFunction()
        {
            NameFilterText = Translator.GetWordFromTranslation("name-research-label-text");
            SourcePathFilterText = Translator.GetWordFromTranslation("source-path-label-text");
            DestPathFilterText = Translator.GetWordFromTranslation("dest-path-label-text");
            ContentResearchCommand = Translator.GetWordFromTranslation("research-button-text");

            HeaderNumberText = Translator.GetWordFromTranslation("number-label-text");
            HeaderNameText = Translator.GetWordFromTranslation("name-research-label-text");
            HeaderSourcePathText = Translator.GetWordFromTranslation("source-path-label-text");
            HeaderDestPathText = Translator.GetWordFromTranslation("dest-path-label-text");
            HeaderTypeText = Translator.GetWordFromTranslation("type-label-text");

            TransferButtonText = Translator.GetWordFromTranslation("save-launcher-transfer-button-text");
            ResetButtonText = Translator.GetWordFromTranslation("save-launcher-reset-button-text");
            ApplyButtonText = Translator.GetWordFromTranslation("save-launcher-apply-button-text");

            LabelExistingDatagridText = Translator.GetWordFromTranslation("save-launcher-existing-datagrid-label-text");
            LabelApplyDatagridText = Translator.GetWordFromTranslation("save-launcher-apply-datagrid-label-text");
            LoadingSaveLabelText = Translator.GetWordFromTranslation("save-launcher-loading-text");
        }

        #region Research
        private bool CanResearch(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING;
        }

        private void Research(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            Task.Run(ResearchAsync);
        }
        private async Task ResearchAsync()
        {
            try
            {
                var resultFromGetSaveWork = Kernel.Operations.SaveWorks.SaveWorkHandler.GetSavedWorks();
                if (!resultFromGetSaveWork.Success) { throw new Exception(resultFromGetSaveWork.Error); }

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    SelectedExistingSaveWorks.Clear();
                    ToSaveList.Clear();

                    ExistingSaveWorks = resultFromGetSaveWork.Data.Where(x =>
                    {
                        return x.Name.Contains(NameFilter) && x.SourcePath.Contains(SourcePathFilter) && x.DestPath.Contains(DestPathFilter);
                    }).ToObservableCollection();
                });
            }
            catch (Exception ex)
            {
                await MessageBoxHandler.ErrorDialogAsync(ex.Message, Translator.GetWordFromTranslation("save-launcher-tab-init-error"));
            }
            finally
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
                });
            }
        }

        protected override void CloseWindows()
        {
            StateHandler.OnFinished -= OnSaveFinished;
            StateHandler.OnCanceled -= OnSaveCanceled;
        }
        #endregion

        #region Transfert Data
        private bool CanTransfert(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && SelectedExistingSaveWorks.Any();
        }

        private void MoveSelectedSaveWork(int id)
        {
            try
            {
                SaveWork? sw = ExistingSaveWorks.FirstOrDefault(s => s.Number == id);
                if (sw == null) { throw new Exception($"No save work with the ID `{id}` !"); }

                ToSaveList.Add(sw);
                ExistingSaveWorks.Remove(sw);
            }
            catch(Exception ex)
            {
                string error = $"Error while moving the save work to the list of save works to launch : {ex.Message}";
                LogHandler.WriteInLog(error, LogLevel.ERROR);
            }
        }
        private void Tranfert(object obj)
        {
            List<int> ids = SelectedExistingSaveWorks.Select(x => x.Number).ToList();
            for (int i = 0; i < ids.Count; i++)
            {
                MoveSelectedSaveWork(ids[i]);
            }
            SelectedExistingSaveWorks.Clear();

            ExistingSaveWorks = ExistingSaveWorks.OrderBy(x => x.Number).ToObservableCollection();
            ToSaveList = ToSaveList.OrderBy(x => x.Number).ToObservableCollection();
        }
        #endregion

        #region Update Commands
        private bool CanReset(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && ToSaveList.Any();
        }
        private void Reset(object obj)
        {
            Research(obj);
        }

        private bool CanApply(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && ToSaveList.Any();
        }

        private void Apply(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = true;
            SharedDataBetweenWindows.ChangeTab(TabIndexMap.Overview);
            Task.Run(ApplyAsync);
        }
        private async Task ApplyAsync()
        {
            try
            {
                // We create the list of processes to launch
                List<Task<ResultWithStatus>> processes = new List<Task<ResultWithStatus>>();
                SaveCreator saveCreator = new SaveCreator();
                foreach (SaveWork save in ToSaveList)
                {
                    processes.Add(Task<ResultWithStatus>.Run(() => saveCreator.LaunchOperation(save)));
                }

                // We get the results from the processes
                ResultWithStatus[] results = await Task.WhenAll(processes);
                string finalResult = "";
                for (int i = 0; i < results.Length; i++)
                {
                    if (!results[i].Success)
                    {
                        finalResult += $"({ToSaveList[i].Number}) {ToSaveList[i].Name} - {results[i].Error}\n";
                    }
                }

                // If there was an error, we throw it
                if (!string.IsNullOrEmpty(finalResult))
                {
                    throw new Exception(finalResult);
                }
            }
            catch(Exception ex)
            {
                await MessageBoxHandler.ErrorDialogAsync(ex.Message);
            }
            finally
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
                    Reset(null);
                });
            }
        }

        /// <summary>
        /// Function called whenever a process is finished.
        /// </summary>
        /// <param name="process">The finished process</param>
        private void OnSaveFinished(SavedAllProcess process)
        {
            MessageBoxHandler.InformationDialog($"{process.Name} - {Translator.GetWordFromTranslation("load-save-success")}\n", "Success");
        }
        /// <summary>
        /// Function called whenever a process is canceled.
        /// </summary>
        /// <param name="process">The finished process</param>
        private void OnSaveCanceled(SavedAllProcess process)
        {
            MessageBoxHandler.InformationDialog($"{process.Name} - {Translator.GetWordFromTranslation("load-save-canceled")}\n", "Success");
        }
        #endregion
    }
}
