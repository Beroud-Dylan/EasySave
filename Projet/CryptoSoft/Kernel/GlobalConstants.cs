namespace Kernel
{
    public static class GlobalConstants
    {
        public readonly static string CryptoFilePath = Path.Combine(GetAppDataFilePath(), "Encryption.json");
        public static string GetAppDataFilePath()
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AppData");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            return folderPath;
        }
    }
}
