using Services;

namespace Kernel.Settings
{
    public class SettingsDataModel
    {
        public string AppLanguage { get; set; }
        public List<string> CustomCompanySoftware { get; set; }
        public List<string> EncryptedExtention { get; set; }
        public List<string> PrioritizedExtention { get; set; }
        public int MaxSimultaneouFileSize { get; set; }
        public LogFormat LogFormat { get; set; }
    }
}
