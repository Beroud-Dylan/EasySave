using Kernel.Convertors;
using Services;

namespace Kernel.DTO
{
    /// <summary>
    /// Enumeration used to specifiy the state of the work of a specific save.
    /// </summary>
    public enum SaveState
    {
        GETFILES = 0,
        FILTERFILES = 1,
        SAVE = 2,
        END = 3,
        ERROR = 4
    }

    public enum SaveType
    {
        DIFFERENTIAL = 0,
        TOTAL = 1
    }

    /// <summary>
    /// Class used to store information about the work of a specific save.
    /// </summary>
    public class SavedAllProcess
    {
        private string name = "";
        public string Name
        {
            get => name;
            set => name = value;
        }
        private string sourcePath = "";
        public string SourcePath
        {
            get => sourcePath;
            set => sourcePath = value;
        }
        private string destPath = "";
        public string DestPath
        {
            get => destPath;
            set => destPath = value;
        }
        private SaveType type = SaveType.TOTAL;
        public SaveType Type
        {
            get => type;
            set => type = value;
        }

        private SaveState state = SaveState.GETFILES;
        public SaveState State
        {
            get => state;
            set => state = value;
        }
        private int nbFilesToCopy = 0;
        public int NbFilesToCopy
        {
            get => nbFilesToCopy;
            set => nbFilesToCopy = value;
        }
        private long totalFilesSize = 0;
        public long TotalFilesSize
        {
            get => totalFilesSize;
            set => totalFilesSize = value;
        }
        private int nbFilesLeftToCopy = 0;
        public int NbFilesLeftToCopy
        {
            get => nbFilesLeftToCopy;
            set => nbFilesLeftToCopy = value;
        }
        private float progression = 0f;
        public float Progression
        {
            get => progression;
            set => progression = value;
        }

        private Guid guid = new Guid();
        public Guid Guid
        {
            get => guid;
            set => guid = value;
        }

        private List<SavedProcessFile> filesToSave = new List<SavedProcessFile>();
        public List<SavedProcessFile> FilesToSave
        {
            get => filesToSave;
            set => filesToSave = value;
        }

        public delegate ResultWithStatus OnModifiedSavedAllProcess();
        public event OnModifiedSavedAllProcess OnModified;

        public SavedAllProcess(string name, string sourcePath, string destPath, SaveType type)
        {
            // We set the default data
            Name = name;
            SourcePath = sourcePath;
            DestPath = destPath;
            State = SaveState.GETFILES;
            Type = type;
            Progression = 0f;
        }
    }
}
