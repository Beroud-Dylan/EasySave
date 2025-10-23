using System.Text.Json;

namespace Services
{
    /// <summary>
    /// Class used to handle translations in different languages.
    /// </summary>
    public class Translator
    {
        public readonly static string TranslationJSONFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"AppData\Translations.json");
        private static string currentLanguage = "en";
        public static string CurrentLanguage
        {
            get => currentLanguage;
            set
            {
                bool isModified = value != currentLanguage;
                currentLanguage = value;

                if (isModified)
                {
                    OnLanguageModifiedEvent?.Invoke();
                }
            }
        }

        public delegate void OnLanguageModified();
        public static event OnLanguageModified OnLanguageModifiedEvent;

        private static Dictionary<string, Dictionary<string, string>> LoadTranslations()
        {
            if (File.Exists(TranslationJSONFilePath))
            {
                string json = File.ReadAllText(TranslationJSONFilePath);
                return JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(json) ?? new Dictionary<string, Dictionary<string, string>>();
            }
            return new Dictionary<string, Dictionary<string, string>>();
        }

        public static ResultWithStatus<List<string>> GetPossibleLanguages()
        {
            try
            {
                if (!File.Exists(TranslationJSONFilePath))
                {
                    throw new Exception("No JSON file found !");
                }

                // We get all the keys from the JSON
                string json = File.ReadAllText(TranslationJSONFilePath);
                Dictionary<string, Dictionary<string, string>> data = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(json) ?? new Dictionary<string, Dictionary<string, string>>();
                
                // We try to get all the languages
                List<string> languages = new List<string>();
                foreach (string languageKey in data.Keys) 
                {
                    languages.Add(Translator.GetWordFromTranslation("translator-this-language", languageKey));
                }

                // We return the languages
                return new ResultWithStatus<List<string>>(languages);
            }
            catch(Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("tranlator-get-possible-languages-error"), ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus<List<string>>(error);
            }
        }
        public static ResultWithStatus SetKeyLanguageFromLanguage(string language)
        {
            try
            {
                if (!File.Exists(TranslationJSONFilePath))
                {
                    throw new Exception("No JSON file found !");
                }

                // We get all the keys from the JSON
                string json = File.ReadAllText(TranslationJSONFilePath);
                Dictionary<string, Dictionary<string, string>> data = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(json) ?? new Dictionary<string, Dictionary<string, string>>();

                // We try to get all the languages
                string keyLanguage = "";
                foreach (string cKeyLanguage in data.Keys)
                {
                    if(Translator.GetWordFromTranslation("translator-this-language", cKeyLanguage) == language)
                    {
                        keyLanguage = cKeyLanguage;
                    }
                }

                // If we didn't find it
                if (string.IsNullOrEmpty(keyLanguage)) 
                {
                    throw new Exception(Translator.GetWordFromTranslation("translator-set-key-language-error"));
                }

                // We modify the key language
                CurrentLanguage = keyLanguage;
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("translator-set-key-language-error"), ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus(error);
            }
        }

        public static string GetWordFromTranslation(string key, string language)
        {
            Dictionary<string, Dictionary<string, string>> translations = LoadTranslations();

            if (translations.TryGetValue(language, out var languageDict))
            {
                if (languageDict.TryGetValue(key, out var translation))
                {
                    return translation;
                }
            }
            return "Translation not found / Traduction impossible.";
        }

        public static string GetWordFromTranslation(string key)
        {
            Dictionary<string, Dictionary<string, string>> translations = LoadTranslations();

            if (translations.TryGetValue(CurrentLanguage, out var languageDict))
            {
                if (languageDict.TryGetValue(key, out var translation))
                {
                    return translation;
                }
            }
            return "Translation not found / Traduction impossible.";
        }

        public static List<string> GetWordsFromTranslation(List<string> keys, string language)
        {
            List<string> translatedWords = new List<string>();
            foreach (var key in keys)
            {
                translatedWords.Add(GetWordFromTranslation(key, language));
            }
            return translatedWords;
        }

        public static List<string> GetWordsFromTranslation(List<string> keys)
        {
            List<string> translatedWords = new List<string>();
            foreach (var key in keys)
            {
                translatedWords.Add(GetWordFromTranslation(key, CurrentLanguage));
            }
            return translatedWords;
        }
    }
}