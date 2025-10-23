namespace Kernel.Data
{
    /// <summary>
    /// Class used to centralize static or constant data (to prevent hardcoding while having a place where to easily change application parameters).
    /// </summary>
    public static class GlobalConstants
    {
        public readonly static string SaveWorkJSONFilePath = Path.Combine(GetAppDataPath(), @"SaveWorks.json");
        public readonly static string StateFilePath = Path.Combine(GetAppDataPath(), @"State.json");
        public readonly static string SettingsPath = Path.Combine(GlobalConstants.GetAppDataPath(), "Settings.json");
        public static string GetAppDataPath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"AppData");
        }

        public readonly static int MinTimeInMillisecondsBeforeUpdatingState = 1;

        public const int MaximumNbSaveWorks = int.MaxValue;
        public const int MaximumNbSavesAtOnce = int.MaxValue;
    }
}
