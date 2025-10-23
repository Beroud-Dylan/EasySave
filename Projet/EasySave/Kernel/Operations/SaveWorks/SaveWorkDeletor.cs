using Kernel.Data;
using Services;

namespace Kernel.Operations.SaveWorks
{
    public class SaveWorkDeletor : ISaveOperation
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
                if (!data.Any())
                {
                    string errorMessage = Translator.GetWordFromTranslation("delete-save-error-no-save", Translator.CurrentLanguage);
                    throw new Exception(errorMessage);
                }

                // We create another save works list which doesn't contain the deleted work
                List<SaveWork> newSaveWorks = new List<SaveWork>();
                for (int i = 0; i < data.Count(); i++)
                {
                    if (work != data[i])
                    {
                        newSaveWorks.Add(data[i]);
                    }
                }

                // We check if the deletion has occured
                if (newSaveWorks.Count == data.Count())
                {
                    string errorMessage = Translator.GetWordFromTranslation("delete-save-error-no-change", Translator.CurrentLanguage);
                    throw new Exception(string.Format(errorMessage, work.Name));
                }

                // We set the save works
                SaveWorkHandler.SetSaveWorks(newSaveWorks);
                LogHandler.WriteInLog(Translator.GetWordFromTranslation("delete-save-get-recap-success", Translator.CurrentLanguage), LogLevel.INFORMATION, work);
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(Translator.GetWordFromTranslation("delete-save-error", Translator.CurrentLanguage), work.Name, ex.Message);
                LogHandler.WriteInLog(errorMessage, LogLevel.ERROR, work);
                return new ResultWithStatus(errorMessage);
            }
        }
    }
}
