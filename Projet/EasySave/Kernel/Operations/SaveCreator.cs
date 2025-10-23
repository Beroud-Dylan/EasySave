using Kernel.Data;
using Kernel.Settings;
using Kernel.State;
using Services;
using System.Diagnostics;
using System.Globalization;


namespace Kernel.Operations
{
    /// <summary>
    /// Class used to launch a save.
    /// </summary>
    public class SaveCreator : ISaveOperation
    {
        #region Save States
        /// <summary>
        /// Function used to get the list of the files to transfer as well as their destination path.
        /// </summary>
        /// <param name="sourceFolderPath">The source folder path.</param>
        /// <param name="destinationFolderPath">The destination folder path.</param>
        private ResultWithStatus<List<SavedProcessFile>> GetFilesToTransfer(string sourceFolderPath, string destinationFolderPath, CancellationToken token)
        {
            try
            {
                List<SavedProcessFile> filesList = new List<SavedProcessFile>();

                if (Directory.Exists(sourceFolderPath))
                {
                    string[] files = Directory.GetFiles(sourceFolderPath);
                    foreach (string file in files)
                    {
                        if(token.IsCancellationRequested)
                        {
                            throw new OperationCanceledException();
                        }
                        string filename = Path.GetFileName(file);
                        if(filename.StartsWith("$"))
                        {
                            continue;
                        }

                        FileInfo fileInfo = new FileInfo(file);

                        string sourcePath = file;
                        string destinationPath = Path.Combine(destinationFolderPath, filename);
                        long fileSize = fileInfo.Length;
                        SavedProcessFile fileToSave = new SavedProcessFile() { Name = filename, SourcePath = sourcePath, DestPath = destinationPath, FileSize = fileSize};
                        
                        filesList.Add(fileToSave);
                    }

                    foreach (string subDirectory in Directory.GetDirectories(sourceFolderPath))
                    {
                        if (token.IsCancellationRequested)
                        {
                            throw new OperationCanceledException();
                        }
                        string relativeSubDirectoryName = Path.GetFileName(subDirectory) ?? "";

                        var result = GetFilesToTransfer(subDirectory, Path.Combine([destinationFolderPath, relativeSubDirectoryName]), token);
                        if (!result.Success)
                        {
                            throw new Exception(result.Error);
                        }
                        else
                        {
                            filesList.AddRange(result.Data);
                        }
                    }
                }
                else
                {
                    throw new Exception(Translator.GetWordFromTranslation("load-save-no-source-folder"));
                }

                return new ResultWithStatus<List<SavedProcessFile>>(filesList);
            }
            catch (OperationCanceledException opcancelex)
            {
                List<SavedProcessFile> list = new List<SavedProcessFile>();
                return new ResultWithStatus<List<SavedProcessFile>>(list);
            }
            catch (Exception ex) 
            {
                return new ResultWithStatus<List<SavedProcessFile>>(ex.Message);
            }
        }

        /// <summary>
        /// Function used to filter the necessary files to transfer (if the save type is differential, we don't save everything).
        /// </summary>
        /// <param name="destFolder">The destination folder.</param>
        /// <param name="files">The files that should be transfered.</param>
        /// <param name="type">The save type.</param>
        /// <returns></returns>
        private ResultWithStatus<List<SavedProcessFile>> FilterSaveFiles(SavedAllProcess process, string destFolder, string sourceFolder, List<SavedProcessFile> files, SaveType type, CancellationToken token)
        {
            try
            {
                if (token.IsCancellationRequested)
                {
                    throw new OperationCanceledException();
                }
                // Depending on the save type
                switch (type) 
                {
                    // If this is a total save, we return it as it is
                    case SaveType.TOTAL:
                        return new ResultWithStatus<List<SavedProcessFile>>(files);
                    // If this is differential
                    case SaveType.DIFFERENTIAL:
                        destFolder = Path.GetDirectoryName(destFolder);
                        if (Directory.Exists(destFolder))
                        {
                            // We first we need to find the latest backup directory
                            // So we get the backup folders that finish with an _T

                            string[] directories = Directory.GetDirectories(destFolder);
                            string[] totalSavedDirectories = directories.Where(x =>
                            {
                                return Path.GetFileName(x).Split("_")[3] == "T";
                            }).ToArray();
                            string[] dateTimes = totalSavedDirectories.Select(x =>
                            {
                                string[] directoryNameParts = Path.GetFileName(x).Split("_");
                                return directoryNameParts[1] + "_" + directoryNameParts[2];
                            }).ToArray();

                            // Then, we try to find the latest directory
                            string lastDirectory = "";
                            DateTime lastDate = DateTime.MinValue;
                            for (int i = 0; i < dateTimes.Length; i++)
                            {
                                if (token.IsCancellationRequested)
                                {
                                    throw new OperationCanceledException();
                                }
                                // We try to parse the date and if it's more recent
                                if (DateTime.TryParseExact(dateTimes[i], "yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime) && dateTime > lastDate)
                                {
                                    // We change the directory backup's path
                                    lastDirectory = totalSavedDirectories[i];
                                    lastDate = dateTime;
                                }
                            }

                            // We then need to filter which files are necessary
                            List<SavedProcessFile> filesToSave = new List<SavedProcessFile>();
                            for (int i = 0; i < files.Count; i++)
                            {
                                if (token.IsCancellationRequested)
                                {
                                    throw new OperationCanceledException();
                                }
                                // We start to get the file paths
                                string sourceFilePath = files[i].SourcePath;
                                string relativePath = Path.GetRelativePath(sourceFolder, sourceFilePath);
                                string backupFilePath = Path.Combine(lastDirectory, relativePath);

                                // We then calculate the checksum
                                DateTime lastWriteTimeSource = File.GetLastWriteTime(sourceFilePath);
                                DateTime lastWriteTimeBackup = File.GetLastWriteTime(backupFilePath);

                                // If the checksum is different, we add the file to the save
                                if(lastWriteTimeSource > lastWriteTimeBackup)
                                {
                                    filesToSave.Add(files[i]);
                                }

                                process.Progression = 0.1f + 0.1f * (i / (float)files.Count);
                                process.LaunchUpdate();
                            }

                            return new ResultWithStatus<List<SavedProcessFile>>(filesToSave);
                        }                        

                        return new ResultWithStatus<List<SavedProcessFile>>(files);
                    // By default, we save it as it is
                    default:
                        string warningMessage = string.Format(Translator.GetWordFromTranslation("filter-save-file-unhandled-save-type", Translator.CurrentLanguage), EnumToStringConvertor.ToCustomString(type));
                        LogHandler.WriteInLog(warningMessage, LogLevel.WARNING);
                        return new ResultWithStatus<List<SavedProcessFile>>(files);
                }
            }
            catch (OperationCanceledException opcancelex)
            {
                List<SavedProcessFile> list = new List<SavedProcessFile>();
                return new ResultWithStatus<List<SavedProcessFile>>(list);
            }
            catch (Exception ex)
            {
                return new ResultWithStatus<List<SavedProcessFile>>(ex.Message);
            }
        }

        /// <summary>
        /// Function used to filter the necessary files to transfer (if the save type is differential, we don't save everything).
        /// </summary>
        /// <param name="process">The current process.</param>
        /// <param name="token">The cancellation token.</param>
        private ResultWithStatus CopyFiles(SavedAllProcess process, CancellationToken token)
        {
            try
            {
                // We launch the saving process
                long savedSize = 0;

                // We order the process files in extension priority order
                List<string> priorityExtensions = new List<string>(AppSettings.Settings.PrioritizedExtention);
                process.FilesToSave = process.FilesToSave.OrderBy(x =>
                {
                    string[] fileNameSplitted = x.Name.Split('.');
                    string extension = "." + fileNameSplitted[fileNameSplitted.Length - 1];
                    int index = priorityExtensions.IndexOf(extension);
                    return index >= 0 ? index : int.MaxValue;
                }).ToList();

                foreach(SavedProcessFile file in process.FilesToSave)
                {
                    // If the file has already been processed
                    if (file.FileTimeTransfert > 0)
                    {
                        savedSize += file.FileSize;
                        continue;
                    }
                    if (token.IsCancellationRequested)
                    {
                        throw new OperationCanceledException();
                    }
                    // We try to create the directory if necessary
                    string directoryPath = Path.GetDirectoryName(file.DestPath);
                    Directory.CreateDirectory(directoryPath);

                    List<string> encryptedExtensions = new List<string>(AppSettings.Settings.EncryptedExtention);

                    // We copy the file
                    Stopwatch stopwatch = Stopwatch.StartNew();
                    if (encryptedExtensions.Contains(Path.GetExtension(file.SourcePath).ToLower()))
                    {
                        Process cryptoProcess = new Process();
                        cryptoProcess.StartInfo.FileName = "cryptosoft.exe";
                        cryptoProcess.StartInfo.Arguments = $"encrypt \"{file.SourcePath}\" \"{file.DestPath}\" {Translator.CurrentLanguage}";
                        cryptoProcess.StartInfo.UseShellExecute = false;
                        cryptoProcess.StartInfo.CreateNoWindow = true;
                        cryptoProcess.Start();
                        cryptoProcess.WaitForExit();
                    }
                    else
                    {
                        File.Copy(file.SourcePath, file.DestPath, true);
                    }
                    stopwatch.Stop();

                    // We modify the data
                    file.FileTimeTransfert = stopwatch.Elapsed.TotalSeconds;
                    file.SavedTime = DateTime.Now;
                    savedSize += file.FileSize;

                    // We update the state
                    process.NbFilesLeftToCopy -= 1;
                    process.Progression = 0.2f + 0.8f * (float)(savedSize / (float)process.TotalFilesSize);
                    process.LaunchUpdate();

                    // We write the log from the saved file
                    LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("load-save-file-success"), file.Name), LogLevel.INFORMATION, file);
                }

                return new ResultWithStatus();
            }
            catch (OperationCanceledException opcancelex)
            {
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                return new ResultWithStatus(ex.Message);
            }
        }
        #endregion

        /// <summary>
        /// Function used to call everything in the right order.
        /// </summary>
        /// <param name="process">The process</param>
        /// <param name="token">The cancellation token.</param>
        private ResultWithStatus CoreOperation(SavedAllProcess process, CancellationToken token)
        {
            try
            {
                // Depending on the state we were in
                if (process.State == SaveState.GETFILES)
                {
                    // We get the files
                    var resultFromGetFiles = GetFilesToTransfer(process.SourcePath, process.DestPath, token);
                    if (!resultFromGetFiles.Success)
                    {
                        throw new Exception(resultFromGetFiles.Error);
                    }
                    if (token.IsCancellationRequested) { throw new OperationCanceledException(); }

                    // We update the process
                    process.FilesToSave = resultFromGetFiles.Data;
                    process.State = SaveState.FILTERFILES;
                    process.Progression = 0.1f;
                    process.LaunchUpdate();
                }
                if (process.State == SaveState.FILTERFILES)
                {
                    // We filter the files
                    var resultFromFiltering = FilterSaveFiles(process, process.DestPath, process.SourcePath, process.FilesToSave, process.Type, token);
                    if (!resultFromFiltering.Success)
                    {
                        throw new Exception(resultFromFiltering.Error);
                    }
                    if (token.IsCancellationRequested) { throw new OperationCanceledException(); }

                    // We finally get the files to save
                    process.FilesToSave = resultFromFiltering.Data;

                    // We update the process
                    process.State = SaveState.SAVE;
                    process.NbFilesToCopy = process.FilesToSave.Count();
                    process.NbFilesLeftToCopy = process.NbFilesToCopy;
                    process.TotalFilesSize = process.FilesToSave.Sum(x => x.FileSize);
                    process.Progression = 0.2f;
                    process.LaunchUpdate();
                }
                if (process.State == SaveState.SAVE)
                {
                    // We save the files
                    var resultFromCopy = CopyFiles(process, token);
                    if (!resultFromCopy.Success)
                    {
                        throw new Exception(resultFromCopy.Error);
                    }
                    if (token.IsCancellationRequested) { throw new OperationCanceledException(); }

                    // We set that the operation finished well
                    process.Progression = 1f;
                    process.State = SaveState.END;
                    process.LaunchUpdate();
                }
                if (process.State == SaveState.END)
                {
                    if (!token.IsCancellationRequested)
                    {
                        ResultWithStatus result = StateHandler.RemovedSavedProcess(process);
                        if (!result.Success)
                        {
                            throw new Exception(result.Error);
                        }
                    }

                    return new ResultWithStatus();
                }

                // If we get here, the process is only in an "error" state
                throw new Exception(Translator.GetWordFromTranslation("save-creator-error"));
            }
            catch (OperationCanceledException opcancelex)
            {
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                process.State = SaveState.ERROR;
                process.LaunchUpdate();
                LogHandler.WriteInLog(ex.Message, LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
        }

        /// <summary>
        /// Function used to save a save work.
        /// </summary>
        /// <param name="work">The save work.</param>
        public ResultWithStatus LaunchOperation(SaveWork work)
        {
            // We first start by modifying the destination folder
            string stateIcone = work.Type switch
            {
                SaveType.TOTAL => "T",
                SaveType.DIFFERENTIAL => "D",
                _ => "U"
            };
            work.DestPath = Path.Combine(work.DestPath, $"{DateTime.Now.ToString("Save_yyyy-MM-dd_HH-mm-ss")}_{stateIcone}");

            // We use a state process to handle the save process
            using (SavedAllProcess process = new SavedAllProcess(work.Name, work.SourcePath, work.DestPath, work.Type))
            {
                try
                {
                    // We add the state to be handled
                    var resultFromAddProcess = StateHandler.AddSavedProcess(process);
                    if (!resultFromAddProcess.Success)
                    {
                        throw new Exception(resultFromAddProcess.Error);
                    }
                    CancellationToken token = resultFromAddProcess.Data;

                   return CoreOperation(process, token);
                }
                catch (OperationCanceledException opcancelex)
                {
                    return new ResultWithStatus();
                }
                catch (Exception ex)
                {
                    process.State = SaveState.ERROR;
                    process.LaunchUpdate();
                    LogHandler.WriteInLog(ex.Message, LogLevel.ERROR, work);
                    return new ResultWithStatus(ex.Message);
                }
            }
        }

        /// <summary>
        /// Function used to resume an active save work
        /// </summary>
        public ResultWithStatus ResumeOperation(SavedAllProcess process)
        {
            try
            {
                // We try to get a cancellation token
                var resultFromGetToken = StateHandler.AddCancellableProcess(process.Guid);
                if (!resultFromGetToken.Success)
                {
                    throw new Exception(resultFromGetToken.Error);
                }
                CancellationToken token = resultFromGetToken.Data;

                return CoreOperation(process, token);
            }
            catch (OperationCanceledException opcancelex)
            {
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                process.State = SaveState.ERROR;
                process.LaunchUpdate();
                LogHandler.WriteInLog(ex.Message, LogLevel.ERROR);
                return new ResultWithStatus(ex.Message);
            }
        }
    }
}
