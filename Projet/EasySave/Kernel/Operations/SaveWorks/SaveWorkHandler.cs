using Kernel.Data;
using Services;
using System.Text.Json;

namespace Kernel.Operations.SaveWorks
{
    public static class SaveWorkHandler
    {
        /// <summary>
        /// Function used to set the save works into the JSON file.
        /// </summary>
        /// <param name="works">The list of works.</param>
        public static ResultWithStatus SetSaveWorks(List<SaveWork> works)
        {
            try
            {
                // We turn the list into a jsonString
                string jsonString = JsonSerializer.Serialize(works, new JsonSerializerOptions { WriteIndented = true });
                // We save it in the right file
                File.WriteAllText(GlobalConstants.SaveWorkJSONFilePath, jsonString);
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("save-handler-set-error", Translator.CurrentLanguage), GlobalConstants.SaveWorkJSONFilePath, ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus(error);
            }
        }

        public static ResultWithStatus SetSaveWork(SaveWork save)
        {
            try
            {
                if (save.Number < 1 || save.Number > GlobalConstants.MaximumNbSaveWorks)
                {
                    string error = string.Format(Translator.GetWordFromTranslation("save-handler-invalid-number"), save.Number);
                    throw new Exception(error);
                }

                 ResultWithStatus<List<SaveWork>> allWorksResult = GetSavedWorks();
                if (!allWorksResult.Success)
                {
                    return new ResultWithStatus(allWorksResult.Error);
                }

                List<SaveWork> works = allWorksResult.Data;

                SaveWork? existingWork = works.FirstOrDefault(work => work.Number == save.Number);
                if (existingWork != null)
                {
                    works.Remove(existingWork);
                }

                works.Add(save);
                string message = string.Format(Translator.GetWordFromTranslation("edit-save-operation-success"), save.Name);
                LogHandler.WriteInLog(message, LogLevel.INFORMATION, save);
                return SetSaveWorks(works);
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("save-handler-set-number-error"), save.Number, ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus(error);
            }
        }



        /// <summary>
        /// Function used to get all the existing save works in the JSON.
        /// </summary>
        /// <returns></returns>
        public static ResultWithStatus<List<SaveWork>> GetSavedWorks()
        {
            try
            {
                // We get the data from the JSON Path
                string jsonString = File.ReadAllText(GlobalConstants.SaveWorkJSONFilePath);
                // We deserialize it into a list of save works
                List<SaveWork>? works = string.IsNullOrEmpty(jsonString) || jsonString == "{}" ? new List<SaveWork>() : JsonSerializer.Deserialize<List<SaveWork>>(jsonString);

                // If there are some existing works
                if (works != null && works.Any())
                {
                    // We check whether or not they were too much Save Works
                    if (works.Count > GlobalConstants.MaximumNbSaveWorks)
                    {
                        List<SaveWork> finalData = works.Take(GlobalConstants.MaximumNbSaveWorks).ToList();
                        string message = Translator.GetWordFromTranslation("view-save-save-has-been-viewed", Translator.CurrentLanguage);
                        LogHandler.WriteInLog(message);
                        return new ResultWithStatus<List<SaveWork>>(finalData);
                    }
                    else
                    {
                        // Else, we just send it as it is
                        string message = Translator.GetWordFromTranslation("view-save-save-has-been-viewed", Translator.CurrentLanguage);
                        LogHandler.WriteInLog(message);
                        return new ResultWithStatus<List<SaveWork>>(works);
                    }
                }
                else
                {
                    // Else, we just return "nothing"
                    string message = Translator.GetWordFromTranslation("view-save-save-has-been-viewed-but-empty", Translator.CurrentLanguage);
                    LogHandler.WriteInLog(message);
                    return new ResultWithStatus<List<SaveWork>>(new List<SaveWork>());
                }
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("save-handler-get-error", Translator.CurrentLanguage), GlobalConstants.SaveWorkJSONFilePath, ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus<List<SaveWork>>(error);
            }
        }


        public static ResultWithStatus<SaveWork> GetSaveWorkByNumber(int n)
        {
            try
            {
                if (n < 1 || n > GlobalConstants.MaximumNbSaveWorks)
                {
                    string error = string.Format(Translator.GetWordFromTranslation("save-handler-invalid-number"), n);
                    throw new Exception(error);
                }

                ResultWithStatus<List<SaveWork>> allWorksResult = GetSavedWorks();
                if (!allWorksResult.Success)
                {
                    return new ResultWithStatus<SaveWork>(allWorksResult.Error);
                }

                SaveWork? foundWork = allWorksResult.Data.FirstOrDefault(work => work.Number == n);

                if (foundWork == null)
                {
                    string error = string.Format(Translator.GetWordFromTranslation("save-handler-not-found"), n);
                    throw new Exception(error);
                }


                return new ResultWithStatus<SaveWork>(foundWork);
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("save-handler-get-number-error"), n, ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus<SaveWork>(error);
            }
        }
    }
}