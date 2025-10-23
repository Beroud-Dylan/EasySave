using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Front_WPF.Logics.Classes;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using Graphics.Logics.Classes.Extensions;
using Kernel.State;
using Services;

namespace Front_WPF.Pages.Overview
{
    public class OverviewViewModel : ViewModel
    {
        #region LanguageDependantTexts

        private string openLogsLabelText;
        public string OpenLogsLabelText
        {
            get => openLogsLabelText;
            set => SetProperty(ref openLogsLabelText, value);
        }
        private string openLogsTooltipText;
        public string OpenLogsTooltipText
        {
            get => openLogsTooltipText;
            set => SetProperty(ref openLogsTooltipText, value);
        }

        private string clearLogsLabelText;
        public string ClearLogsLabelText
        {
            get => clearLogsLabelText;
            set => SetProperty(ref clearLogsLabelText, value);
        }
        private string clearLogsTooltipText;
        public string ClearLogsTooltipText
        {
            get => clearLogsTooltipText;
            set => SetProperty(ref clearLogsTooltipText, value);
        }

        private string clearConsoleLogsLabelText;
        public string ClearConsoleLogsLabelText
        {
            get => clearConsoleLogsLabelText;
            set => SetProperty(ref clearConsoleLogsLabelText, value);
        }
        private string clearConsoleLogsTooltipText;
        public string ClearConsoleLogsTooltipText
        {
            get => clearConsoleLogsTooltipText;
            set => SetProperty(ref clearConsoleLogsTooltipText, value);
        }

        private string runningProcessesLabelText;
        public string RunningProcessesLabelText
        {
            get => runningProcessesLabelText;
            set => SetProperty(ref runningProcessesLabelText, value);
        }
        private string noRunningProcessesLabelText;
        public string NoRunningProcessesLabelText
        {
            get => noRunningProcessesLabelText;
            set => SetProperty(ref noRunningProcessesLabelText, value);
        }

        private string noLogLabelText;
        public string NoLogLabelText
        {
            get => noLogLabelText;
            set => SetProperty(ref noLogLabelText, value);
        }
        #endregion

        #region Variables
        private ObservableCollection<LogRow> logRowsList = new ObservableCollection<LogRow>();
        public ObservableCollection<LogRow> LogRowsList
        {
            get => logRowsList;
            set => SetProperty(ref logRowsList, value);
        }

        private object displayedSaveWorksLock = new object();
        private ObservableCollection<DisplaySavedAllProcess> displayedSaveWorksList = new ObservableCollection<DisplaySavedAllProcess>();
        public ObservableCollection<DisplaySavedAllProcess> DisplayedSaveWorksList
        {
            get => displayedSaveWorksList;
            set => SetProperty(ref displayedSaveWorksList, value);
        }

        private bool areProcessesRunning = false;
        public bool AreProcessesRunning
        {
            get => DisplayedSaveWorksList.Any();
            set => SetProperty(ref areProcessesRunning, value);
        }
        private bool areLogsHere = false;
        public bool AreLogsHere
        {
            get => LogRowsList.Any();
            set => SetProperty(ref areLogsHere, value);
        }
        #endregion

        #region Commands
        public ICommand OpenLogsCommand { get; set; }
        public ICommand ClearConsoleLogsCommand { get; set; }
        public ICommand ClearLogsCommand { get; set; }
        #endregion

        public OverviewViewModel()
        {
            OpenLogsCommand = new RelayCommand(OpenLogs,CanOpenLogs);
            ClearLogsCommand = new RelayCommand(ClearLogs, CanClearLogs);
            ClearConsoleLogsCommand = new RelayCommand(ClearConsoleLogs, CanClearConsoleLogs);
            LogHandler.OnLogModifiedFunctions += OnLogModified;
            StateHandler.OnModified += OnStateModified;

            OnTranslationUpdatedFunction();
        }

        #region Init and Destroy
        private void OnLogModified(List<LogDataTemplate> logs)
        {
            try
            {
                // We turn it into the right list of classes
                List<LogRow> newLogs = new List<LogRow>();
                foreach (LogDataTemplate log in logs)
                {
                    newLogs.Add(new LogRow()
                    {
                        LogMessage = log.Message,
                        LogDate = DateTime.Parse(log.Date),
                        LogType = log.Level.ToLower() switch
                        {
                            "information" => LogLevel.INFORMATION,
                            "error" => LogLevel.ERROR,
                            "warning" => LogLevel.WARNING,
                            _ => LogLevel.INFORMATION
                        }
                    });
                }

                // We order them
                newLogs = newLogs.OrderByDescending(x => x.LogDate).ToList();
                // We save only the last 100 ones
                newLogs = newLogs.Take(100).ToList();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    LogRowsList = newLogs.ToObservableCollection();
                    AreLogsHere = LogRowsList.Any();
                });
            }
            catch (Exception ex)
            {
                string error = $"Error while reading logs: {ex.Message}";
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(error);
            }
        }
        private void OnStateModified(List<SavedAllProcess> processes)
        {
            try
            {
                lock (displayedSaveWorksLock)
                {
                    // We initialize the new processes to add
                    List<DisplaySavedAllProcess> toAddProcesses = new List<DisplaySavedAllProcess>();
                    foreach (var process in processes)
                    {
                        // If this one already exists
                        DisplaySavedAllProcess? existingProcess = DisplayedSaveWorksList.Any() ? DisplayedSaveWorksList.Where(x => x.Guid == process.Guid).FirstOrDefault() : null;
                        if (existingProcess != null)
                        {
                            // We update its data only if it has progress
                            if (existingProcess.Progression < process.Progression)
                            {
                                existingProcess.UpdateData(process);
                            }
                        }
                        else
                        {
                            // Else we add it
                            toAddProcesses.Add(new DisplaySavedAllProcess(process));
                        }
                    }
                    List<DisplaySavedAllProcess> toRemoveProcesses = DisplayedSaveWorksList.Where(existingProcess => !processes.Any(p => p.Guid == existingProcess.Guid)).ToList();

                    if (toAddProcesses.Any() || toRemoveProcesses.Any())
                    {
                        // When we're on the UI thread
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            // We add and remove the new processes
                            foreach (DisplaySavedAllProcess process in toAddProcesses)
                            {
                                DisplayedSaveWorksList.Add(process);
                            }
                            foreach (DisplaySavedAllProcess process in toRemoveProcesses)
                            {
                                DisplayedSaveWorksList.Remove(process);
                            }
                            AreProcessesRunning = DisplayedSaveWorksList.Any();
                        });
                    }
                }
            }               
            catch (Exception ex)
            {
                string error = $"Error while reading processes: {ex.Message}";
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                MessageBoxHandler.ErrorDialog(error);
            }
        }

        protected override void OnTranslationUpdatedFunction()
        {
            OpenLogsLabelText = Translator.GetWordFromTranslation("overview-open-logs-label-text");
            OpenLogsTooltipText = Translator.GetWordFromTranslation("overview-open-logs-tooltip-text");
            ClearConsoleLogsLabelText = Translator.GetWordFromTranslation("overview-clear-console-label-text");
            ClearConsoleLogsTooltipText = Translator.GetWordFromTranslation("overview-clear-console-tooltip-text");
            ClearLogsLabelText = Translator.GetWordFromTranslation("overview-clear-logs-label-text");
            ClearLogsTooltipText = Translator.GetWordFromTranslation("overview-clear-logs-tooltip-text");

            RunningProcessesLabelText = Translator.GetWordFromTranslation("overview-running-processes-label-text");
            NoRunningProcessesLabelText = Translator.GetWordFromTranslation("overview-no-running-processes-label-text");
            NoLogLabelText = Translator.GetWordFromTranslation("overview-no-log-label-text");
        }

        protected override void CloseWindows()
        {
            LogHandler.OnLogModifiedFunctions -= OnLogModified;
            StateHandler.OnModified -= OnStateModified;
        }
        #endregion

        #region Log Handling Functions
        private bool CanClearConsoleLogs(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && LogRowsList.Any();
        }

        private void ClearConsoleLogs(object obj)
        {
            LogRowsList.Clear();
            AreLogsHere = LogRowsList.Any();
        }

        private bool CanClearLogs(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && File.Exists(LogHandler.GetLogFilePath()) && !DisplayedSaveWorksList.Any();
        }

        private void ClearLogs(object obj)
        {
            if (MessageBoxHandler.ConfirmationDialog("Souhaitez-vous vraiment supprimer les logs ? Cette action est irréversible.", "Confirmation de suppression de logs"))
            {
                ResultWithStatus result = LogHandler.ClearLogs();
                if (result.Success)
                {
                    MessageBoxHandler.InformationDialog("Logs supprimés avec succès !", "Suppression de logs");
                }
                else
                {
                    MessageBoxHandler.ErrorDialog($"Erreur lors de la suppression des logs : {result.Error}");
                }
            }
        }
        private bool CanOpenLogs(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && File.Exists(LogHandler.GetLogFilePath());
        }

        private void OpenLogs(object obj)
        {
            LogHandler.OpenLogs();
        }
        #endregion
    }
}
