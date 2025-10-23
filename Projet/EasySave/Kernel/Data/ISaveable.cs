namespace Kernel.Data
{
    public interface ISaveable
    {
        public string Name { get; set; }
        public string SourcePath { get; set; }
        public string DestPath { get; set; }
    }
}
