using Front.Logics.Classes.Extensions.MVVM;
using Kernel.DTO;

namespace Front.Pages.Overview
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
    }
}