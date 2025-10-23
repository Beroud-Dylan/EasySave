using System.Windows;
using System.Windows.Input;
using Front_WPF.Logics;
using Front_WPF.Logics.Classes;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using Kernel.Operations;
using Kernel.State;
using Services;

namespace Front_WPF.Pages.Overview
{
    public class DisplaySavedAllProcess : ViewModel
    {
        #region Variables
        private string name = "";
        public string Name
        {
            get => name;
            set => name = value;
        }

        private SaveState state = SaveState.GETFILES;
        public SaveState State
        {
            get => state;
            set => SetProperty(ref state, value);
        }
        private int nbFilesToCopy = 0;
        public int NbFilesToCopy
        {
            get => nbFilesToCopy;
            set => SetProperty(ref nbFilesToCopy, value);
        }
        private long totalFilesSize = 0;
        public long TotalFilesSize
        {
            get => totalFilesSize;
            set => SetProperty(ref totalFilesSize, value);
        }
        private int nbFilesLeftToCopy = 0;
        public int NbFilesLeftToCopy
        {
            get => nbFilesLeftToCopy;
            set => SetProperty(ref nbFilesLeftToCopy, value);
        }
        private float progression = 0f;
        public float Progression
        {
            get => progression;
            set => SetProperty(ref progression, value);
        }

        private Guid guid = Guid.NewGuid();
        public Guid Guid
        {
            get => guid;
            set => SetProperty(ref guid, value);
        }

        private bool isPaused = false;
        public bool IsPaused
        {
            get => isPaused;
            set => SetProperty(ref isPaused, value);
        }

        private bool wasPreviouslySaved = false;
        private bool isForcedPaused = false;
        #endregion

        #region Commands
        public ICommand PauseProcessCommand { get; set; }
        public ICommand ResumeProcessCommand { get; set; }
        public ICommand CancelProcessCommand { get; set; }
        #endregion

        public DisplaySavedAllProcess(SavedAllProcess savedAllProcess)
        {
            Name = savedAllProcess.Name;
            State = savedAllProcess.State;
            NbFilesToCopy = savedAllProcess.NbFilesToCopy;
            TotalFilesSize = savedAllProcess.TotalFilesSize;
            NbFilesLeftToCopy = savedAllProcess.NbFilesLeftToCopy;
            Progression = savedAllProcess.Progression;
            Guid = savedAllProcess.Guid;

            PauseProcessCommand = new RelayCommand(PauseProcess, CanPauseProcess);
            ResumeProcessCommand = new RelayCommand(ResumeProcess, CanResumeProcess);
            CancelProcessCommand = new RelayCommand(CancelProcess, CanCancelProcess);

            ProcessWatcher.OnWorkProcessDetected += OnWorkProcessActivated;
            ProcessWatcher.OnWorkProcessStopDetected += OnWorkProcessDesactivated;
        }
        protected override void CloseWindows()
        {
            ProcessWatcher.OnWorkProcessDetected -= OnWorkProcessActivated;
            ProcessWatcher.OnWorkProcessStopDetected -= OnWorkProcessDesactivated;
        }

        public void UpdateData(SavedAllProcess savedAllProcess)
        {
            Name = savedAllProcess.Name;
            State = savedAllProcess.State;
            NbFilesToCopy = savedAllProcess.NbFilesToCopy;
            TotalFilesSize = savedAllProcess.TotalFilesSize;
            NbFilesLeftToCopy = savedAllProcess.NbFilesLeftToCopy;
            Progression = savedAllProcess.Progression;
        }

        #region Other Process Handling
        private void OnWorkProcessActivated()
        {
            wasPreviouslySaved = IsPaused;
            PauseProcessCommand.Execute(null);
            isForcedPaused = true;
        }
        private void OnWorkProcessDesactivated()
        {
            if (!wasPreviouslySaved)
            {
                ResumeProcessCommand.Execute(null);
            }
            isForcedPaused = false;
        }
        #endregion

        #region Process Handling Functions
        private bool CanResumeProcess(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && IsPaused && !isForcedPaused;
        }
        private void ResumeProcess(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
            IsPaused = false;
            Task.Run(ResumeProcessAsync);
        }
        private async Task ResumeProcessAsync()
        {
            try
            {
                ResultWithStatus result = await StateHandler.ResumeSavedProcess(Guid);
                if(!result.Success) { throw new Exception(result.Error); }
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
                });
            }
        }

        private bool CanPauseProcess(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING && !IsPaused;
        }
        private void PauseProcess(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
            Task.Run(PauseProcessAsync);
        }
        private async Task PauseProcessAsync()
        {
            try
            {
                ResultWithStatus result = StateHandler.CancelCancellableProcess(Guid);
                if (!result.Success) { throw new Exception(result.Error); }

                IsPaused = true;
            }
            catch (Exception ex)
            {
                await MessageBoxHandler.ErrorDialogAsync(ex.Message);
            }
            finally
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
                });
            }
        }

        private bool CanCancelProcess(object obj)
        {
            return !IS_ASYNCHRONOUS_PROCESS_EXECUTING;
        }
        private void CancelProcess(object obj)
        {
            IS_ASYNCHRONOUS_PROCESS_EXECUTING = false;
            Task.Run(CancelProcessAsync);
        }
        private async Task CancelProcessAsync()
        {
            try
            {
                ResultWithStatus result = StateHandler.CancelCancellableProcess(Guid);
                if (!result.Success) { throw new Exception(result.Error); }

                result = StateHandler.RemovedSavedProcess(Guid, true);
                if (!result.Success) { throw new Exception(result.Error); }
            }
            catch (Exception ex) 
            {
                await MessageBoxHandler.ErrorDialogAsync(ex.Message);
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
    }
}
