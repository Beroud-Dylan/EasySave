using System.Text.Json;
using Kernel.Data;
using Kernel.Operations;
using Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Kernel.State
{
    /// <summary>
    /// Class used to handle the state of each work. 
    /// </summary>
    public static class StateHandler
    {
        private static List<SavedAllProcess> currentSavesHandled = new List<SavedAllProcess>();
        private static object currentSavesHandledLock = new object();

        private static List<ProcessCancelManager> processCancelManagers = new List<ProcessCancelManager>();
        private static object processCancelManagersLock = new object();

        private static object _jsonStateFileLock = new object();
        private static DateTime lastUpdateLaunched = DateTime.Now;

        public delegate void OnSaveStateChange(List<SavedAllProcess> data);
        public static event OnSaveStateChange OnModified;

        public delegate void OnSaveStateCanceled(SavedAllProcess data);
        public static event OnSaveStateCanceled OnCanceled;

        public delegate void OnSaveStateFinished(SavedAllProcess data);
        public static event OnSaveStateFinished OnFinished;

        #region Cancellation Handling
        public static ResultWithStatus<CancellationToken> AddCancellableProcess(Guid givenProcessId)
        {
            try
            {
                lock (processCancelManagersLock)
                {
                    ProcessCancelManager processCancelManager = new ProcessCancelManager(givenProcessId);
                    if (!processCancelManagers.Select(x => x.ProcessId).Contains(givenProcessId))
                    {
                        processCancelManagers.Add(processCancelManager);
                    }
                    return new ResultWithStatus<CancellationToken>(processCancelManager.CancellationTokenSource.Token);
                }
            }
            catch (Exception ex)
            {
                return new ResultWithStatus<CancellationToken>(ex.Message);
            }
        }
        public static ResultWithStatus CancelCancellableProcess(Guid givenProcessId)
        {
            try
            {
                ProcessCancelManager? processIndex = processCancelManagers.Where(x => x.ProcessId == givenProcessId).FirstOrDefault();
                if (processIndex != null)
                {
                    processIndex.CancellationTokenSource.Cancel();
                }
                return RemoveCancellableProcess(givenProcessId);
            }
            catch (Exception ex)
            {
                return new ResultWithStatus(ex.Message);
            }
        }
        private static ResultWithStatus RemoveCancellableProcess(Guid givenProcessId)
        {
            try
            {
                lock (processCancelManagersLock)
                {
                    ProcessCancelManager? processIndex = processCancelManagers.Where(x => x.ProcessId == givenProcessId).FirstOrDefault();
                    if (processIndex != null)
                    {
                        processCancelManagers.Remove(processIndex);
                    }
                }
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                return new ResultWithStatus(ex.Message);
            }
        }
        #endregion

        #region Process Handling
        /// <summary>
        /// Function used to add a save process working.
        /// </summary>
        /// <param name="process">The current saved process.</param>
        public static ResultWithStatus<CancellationToken> AddSavedProcess(SavedAllProcess process)
        {
            try
            {
                lock (currentSavesHandledLock)
                {
                    // If the process isn't currently handled
                    if (!currentSavesHandled.Contains(process))
                    {
                        // We check if the limit is reached
                        if (currentSavesHandled.Count >= GlobalConstants.MaximumNbSavesAtOnce)
                        {
                            throw new Exception(string.Format(Translator.GetWordFromTranslation("state-add-too-much-error"), GlobalConstants.MaximumNbSaveWorks));
                        }

                        // We add it
                        currentSavesHandled.Add(process);

                        ResultWithStatus<CancellationToken> result = AddCancellableProcess(process.Guid);
                        if (!result.Success)
                        {
                            throw new Exception(result.Error);
                        }
                        process.OnModified += UpdateState;
                        ResultWithStatus resultFromUpdate = UpdateState();
                        if (!resultFromUpdate.Success)
                        {
                            throw new Exception(resultFromUpdate.Error);
                        }
                        return new ResultWithStatus<CancellationToken>(result.Data);
                    }
                    else
                    {
                        string error = string.Format(Translator.GetWordFromTranslation("save-handler-process-already-exists-error"));
                        throw new Exception();
                    }
                }
            }
            catch(Exception e) 
            {
                string error = string.Format(Translator.GetWordFromTranslation("state-add-error"), e.Message);
                return new ResultWithStatus<CancellationToken>(error);
            }
        }
        /// <summary>
        /// Function used to resume a saved process.
        /// </summary>
        /// <param name="givenProcessId">The GUID of the saved process.</param>
        /// <returns></returns>
        public static async Task<ResultWithStatus> ResumeSavedProcess(Guid givenProcessId)
        {
            try
            {
                SavedAllProcess? process = currentSavesHandled.Where(x => x.Guid == givenProcessId).FirstOrDefault();
                if (process != null)
                {
                    SaveCreator resumer = new SaveCreator();
                    return await Task.Run(() => resumer.ResumeOperation(process));
                }
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                return new ResultWithStatus(ex.Message);
            }
        }

        /// <summary>
        /// Function used to remove a save process working.
        /// </summary>
        /// <param name="process">The saved process to remove.</param>
        public static ResultWithStatus RemovedSavedProcess(SavedAllProcess process, bool isCanceled = false)
        {
            try
            {
                lock (currentSavesHandledLock)
                {
                    // If a process was being made, we can remove it
                    if (currentSavesHandled.Contains(process))
                    {
                        ResultWithStatus result = RemoveCancellableProcess(process.Guid);
                        if (!result.Success)
                        {
                            throw new Exception(result.Error);
                        }
                        currentSavesHandled.Remove(process);
                        process.OnModified -= UpdateState;

                        // Depending on whether it finished or not
                        if (isCanceled)
                        {
                            LogHandler.WriteInLog($"{process.Name} - " + Translator.GetWordFromTranslation("load-save-canceled"), LogLevel.INFORMATION);
                            OnCanceled?.Invoke(process);
                        }
                        else
                        {
                            LogHandler.WriteInLog($"{process.Name} - " + Translator.GetWordFromTranslation("load-save-success"), LogLevel.INFORMATION);
                            OnFinished?.Invoke(process);
                        }

                        return UpdateState();
                    }

                    return new ResultWithStatus();
                }
            }
            catch (Exception e)
            { 
                string error = string.Format(Translator.GetWordFromTranslation("state-remove-error"), e.Message);
                return new ResultWithStatus(error);
            }
        }
        public static ResultWithStatus RemovedSavedProcess(Guid guid, bool isCanceled = false)
        {
            try
            {
                // If a process was being made, we can remove it
                SavedAllProcess? process = currentSavesHandled.Where(x => x.Guid == guid).FirstOrDefault();
                if (process != null)
                {
                    return RemovedSavedProcess(process, isCanceled);
                }

                return new ResultWithStatus();
            }
            catch (Exception e)
            {
                string error = string.Format(Translator.GetWordFromTranslation("state-remove-error"), e.Message);
                return new ResultWithStatus(error);
            }
        }

        private static ResultWithStatus UpdateState()
        {
            try
            {
                // We modify the JSON file
                lock(_jsonStateFileLock)
                { 
                    string jsonString = JsonSerializer.Serialize(currentSavesHandled, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(GlobalConstants.StateFilePath, jsonString);
                }

                // We trigger the event that the list has been modified
                if((DateTime.Now - lastUpdateLaunched).TotalMilliseconds >= GlobalConstants.MinTimeInMillisecondsBeforeUpdatingState)
                {
                    OnModified?.Invoke(currentSavesHandled);
                    lastUpdateLaunched = DateTime.Now;
                }
                return new ResultWithStatus();
            }
            catch (Exception e)
            {
                string error = string.Format(Translator.GetWordFromTranslation("state-update-error", Translator.CurrentLanguage), e.Message);
                return new ResultWithStatus(error);
            }
        }
        #endregion
    }
}
