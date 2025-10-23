using System;
using System.IO;
using System.Text.Json;
using Kernel.Data;
using Services;

namespace Kernel.Settings
{
    public static class AppSettings
    {

        public static SettingsDataModel Settings = new SettingsDataModel();
        private static object settingsLock = new object();

        //static constructor that loads params when settings are initialized for the first time
        static AppSettings()
        {
            LoadSettings();
        }

        public static ResultWithStatus LoadSettings()
        {
            try
            {
                if (File.Exists(GlobalConstants.SettingsPath))
                {
                    string json = File.ReadAllText(GlobalConstants.SettingsPath);
                    var settings = JsonSerializer.Deserialize<SettingsDataModel>(json);

                    if (settings != null)
                    {
                        Settings.AppLanguage = settings.AppLanguage ?? "en";
                        Settings.CustomCompanySoftware = settings.CustomCompanySoftware ?? new List<string>();
                        Settings.MaxSimultaneouFileSize = settings.MaxSimultaneouFileSize;
                        Settings.EncryptedExtention = settings.EncryptedExtention ?? new List<string>();
                        Settings.PrioritizedExtention = settings.PrioritizedExtention ?? new List<string>();
                        Settings.LogFormat = settings.LogFormat;
                    }
                    Translator.CurrentLanguage = Settings.AppLanguage;
                    LogHandler.ThisLogFormat = Settings.LogFormat;
                }
                else
                {
                    throw new Exception($"Error : No settings file detected at {GlobalConstants.SettingsPath}");
                }
                return new ResultWithStatus();

            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog($"Error loading settings : {ex.Message}", LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
            
        }
        public static ResultWithStatus SaveSettings()
        {
            try
            {
                string json = JsonSerializer.Serialize(Settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(GlobalConstants.SettingsPath, json);
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog($"Error saving settings : {ex.Message}", LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
            
        }

        public static ResultWithStatus SetAppLanguage(string language)
        {
            try
            {
                var result = Translator.SetKeyLanguageFromLanguage(language);

                if (!result.Success)
                {
                    throw new Exception();
                }

                Settings.AppLanguage = Translator.CurrentLanguage;
                SaveSettings();
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog($"Error setting app language : {ex.Message}", LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
        }

        public static ResultWithStatus SetLogFormat(LogFormat logFormat)
        {
            try
            {
                var result = LogHandler.SetThisLogFormat(logFormat);

                if (!result.Success)
                {
                    throw new Exception();
                }

                Settings.LogFormat = LogHandler.ThisLogFormat;
                SaveSettings();
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog($"Error setting app language : {ex.Message}", LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
        }

        public static ResultWithStatus SetCustomCompanySoftware(List<string> softwares)
        {
            try
            {
                List<string> softs = new List<string>();

                if(softwares != null)
                {
                    foreach (string software in softwares)
                    {
                        softs.Add(software);
                    }
                }
                
                Settings.CustomCompanySoftware = softs;
                SaveSettings();
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog($"Error setting company software : {ex.Message}", LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
        }

        public static ResultWithStatus SetEncryptedExtentions(List<string> extensions)
        {
            try
            {
                List<string> ext = new List<string>();

                if (extensions != null)
                {
                    foreach (string software in extensions)
                    {
                        ext.Add(software);
                    }
                }

                Settings.EncryptedExtention = ext;
                SaveSettings();
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog($"Error setting company software : {ex.Message}", LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
        }

        public static ResultWithStatus SetPrioritizedExtentions(List<string> extensions)
        {
            try
            {
                List<string> ext = new List<string>();

                if (extensions != null)
                {
                    foreach (string software in extensions)
                    {
                        ext.Add(software);
                    }
                }

                Settings.PrioritizedExtention = ext;
                SaveSettings();
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog($"Error setting company software : {ex.Message}", LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
        }

        public static ResultWithStatus SetMaximumSimultaneousFileSize(int fileSize)
        {
            try
            {
                Settings.MaxSimultaneouFileSize = fileSize;
                SaveSettings();
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog($"Error setting maximum simultaneous file size : {ex.Message}", LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
        }
    }
}
