using Kernel.Data;
using Services;

namespace Kernel.Operations.SaveWorks
{
    /// <summary>
    /// Class used to create a new work for a save.
    /// </summary>
    public class SaveWorkCreator : ISaveOperation
    {
        public ResultWithStatus LaunchOperation(SaveWork work)
        {
            try
            {
                // We first get all the existing save works
                ResultWithStatus<List<SaveWork>> resultFromGetExistingSaveWorks = SaveWorkHandler.GetSavedWorks();
                if (!resultFromGetExistingSaveWorks.Success)
                {
                    return new ResultWithStatus(resultFromGetExistingSaveWorks.Error);
                }
                List<SaveWork> data = resultFromGetExistingSaveWorks.Data;

                // We check if there are any existing works
                if (data.Any())
                {
                    // If the number of existing works is full
                    if (data.Count() >= GlobalConstants.MaximumNbSaveWorks)
                    {
                        string errorMessage = Translator.GetWordFromTranslation("create-save-error-too-much", Translator.CurrentLanguage);
                        throw new Exception(string.Format(errorMessage, GlobalConstants.MaximumNbSaveWorks));
                    }                    
                    else
                    {
                        List<int> existingSaveNumbers = new List<int>();
                        foreach (SaveWork existingWork in data)
                        {
                            existingSaveNumbers.Add(existingWork.Number);
                        }
                        if (existingSaveNumbers.Contains(work.Number))
                        {
                            string errorMessage = Translator.GetWordFromTranslation("create-save-error-save-number-already-exists", Translator.CurrentLanguage);
                            throw new Exception(errorMessage);
                        }
                        else
                        {
                            data.Add(work);
                            SaveWorkHandler.SetSaveWorks(data);
                        }
                    }
                }
                else
                {
                    // We set the save works
                    SaveWorkHandler.SetSaveWorks([work]);
                }
                LogHandler.WriteInLog(Translator.GetWordFromTranslation("create-save-get-recap-success", Translator.CurrentLanguage), LogLevel.INFORMATION, work);
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                string errorMessasge = string.Format(Translator.GetWordFromTranslation("create-save-error", Translator.CurrentLanguage), work, ex.Message);
                LogHandler.WriteInLog(errorMessasge, LogLevel.ERROR, work);
                return new ResultWithStatus(errorMessasge);
            }
        }
    }
}
