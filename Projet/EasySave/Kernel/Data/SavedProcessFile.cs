namespace Kernel.Data
{
    /// <summary>
    /// Class used to store informations about the save of a specific file.
    /// </summary>
    public class SavedProcessFile : ISaveable
    {
        // Name of the file saved
        public string Name { get; set; }
        public string SourcePath { get; set; }
        public string DestPath { get; set; }
        public long FileSize { get; set; }
        public double FileTimeTransfert { get; set; }
        public DateTime SavedTime { get; set; }

        public override string ToString()
        {
            return $"{Name} - {SourcePath} -> {DestPath} | Size: {FileSize} bytes | Time: {FileTimeTransfert}s | Saved: {SavedTime:yyyy-MM-dd HH:mm:ss}";
        }

    }
}
