using Kernel.Data;
using Kernel.Operations;
using Kernel.Operations.SaveWorks;
using Kernel.State;
using Services;

namespace Front_Console
{
    public class Program
    {
        public static string GREEN = Console.IsOutputRedirected ? "" : "\x1b[92m";
        public static string NORMAL = Console.IsOutputRedirected ? "" : "\x1b[39m";
        private static bool is_asynchronous_operation_executing = false;

        /// <summary>
        /// Start point of the project.
        /// </summary>
        /// <param name="args">All the specified arguments.</param>
        public static void Main(string[] args)
        {
            // If the app is launched from the shell
            if (args.Length > 0)
            {
                Translator.CurrentLanguage = "en";
                HandleShell(args);
            }
            else
            {
                // Else, we ask for the language to use
                if (UserChoicePicker(["English", "Français"],
                    "░▒▓████████▓▒░░▒▓██████▓▒░ ░▒▓███████▓▒░▒▓█▓▒░░▒▓█▓▒░       ░▒▓███████▓▒░░▒▓██████▓▒░░▒▓█▓▒░░▒▓█▓▒░▒▓████████▓▒░ \r\n░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░      ░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░▒▓█▓▒░░▒▓█▓▒░▒▓█▓▒░        \r\n░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░      ░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░░▒▓█▓▒▒▓█▓▒░░▒▓█▓▒░        \r\n░▒▓██████▓▒░ ░▒▓████████▓▒░░▒▓██████▓▒░ ░▒▓██████▓▒░        ░▒▓██████▓▒░░▒▓████████▓▒░░▒▓█▓▒▒▓█▓▒░░▒▓██████▓▒░   \r\n░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░      ░▒▓█▓▒░  ░▒▓█▓▒░                 ░▒▓█▓▒░▒▓█▓▒░░▒▓█▓▒░ ░▒▓█▓▓█▓▒░ ░▒▓█▓▒░        \r\n░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░      ░▒▓█▓▒░  ░▒▓█▓▒░                 ░▒▓█▓▒░▒▓█▓▒░░▒▓█▓▒░ ░▒▓█▓▓█▓▒░ ░▒▓█▓▒░        \r\n░▒▓████████▓▒░▒▓█▓▒░░▒▓█▓▒░▒▓███████▓▒░   ░▒▓█▓▒░          ░▒▓███████▓▒░░▒▓█▓▒░░▒▓█▓▒░  ░▒▓██▓▒░  ░▒▓████████▓▒░ \r\n                                                                                                                 \r\n                                                                                                                 \r\n" + "Please select the language you want to use. | Veuillez sélectionner la langue de votre choix."
                    )
                    == 0)
                {
                    Translator.CurrentLanguage = "en";
                }
                else
                {
                    Translator.CurrentLanguage = "fr";
                }

                // We load the main menu
                MainMenu();
            }
        }

        #region From Shell Handling
        private readonly static List<int> validNumbers = Enumerable.Range(1, GlobalConstants.MaximumNbSaveWorks).ToList();
        private readonly static string[] validCommands = { "load", "load-multiple", "load-a-to-b", "load-all" };

        /// <summary>
        /// Function used to display an error when the app is launched from shell.
        /// </summary>
        private static void GetShellStartErrorMessage()
        {
            Console.WriteLine();
            Console.WriteLine("Appuyez sur une touche pour quitter. | Press any key to leave.");
            Console.ReadLine();
            Environment.Exit(0);
        }

        /// <summary>
        /// Function used to handle the app when it's launched from shell.
        /// </summary>
        private static void HandleShell(string[] args)
        {
            try
            {
                // We start by checking if we got a valid command
                string command = args[0];
                if (!validCommands.Contains(command))
                {
                    throw new Exception(string.Format(Translator.GetWordFromTranslation("command-selection-no-command-selected"), args[0]));
                }

                List<int> saves = new List<int>();
                string[] saveNumbers = args[1].Split('-');
                List<string> invalidNumbers = [];

                switch (command.ToLower())
                {
                    case "load":
                        // If the number after the command load is a valid number, then we add it
                        if (int.TryParse(args[1], out int save) && validNumbers.Contains(save))

                        {
                            saves.Add(save);
                        }
                        else
                        {
                            throw new Exception(string.Format(Translator.GetWordFromTranslation("load-save-not-valid-save-number"), args[1]));
                        }
                        break;
                    case "load-multiple":
                        // For each number, we either add it to the save list or the invalid numbers list
                        foreach (string s in saveNumbers)
                        {
                            if (!(int.TryParse(s, out int n) && validNumbers.Contains(n)))
                            {
                                invalidNumbers.Add(s);
                            }
                            else
                            {
                                saves.Add(n);
                            }
                        }

                        // If there are invalid numbers
                        if (invalidNumbers.Count > 0)
                        {
                            throw new Exception(string.Format(Translator.GetWordFromTranslation("load-multiple-save-invalid-number"), string.Join(" ", invalidNumbers)));
                        }
                        // If there are too much saves
                        else if (saves.Count > GlobalConstants.MaximumNbSaveWorks)
                        {
                            throw new Exception(string.Format(Translator.GetWordFromTranslation("load-multiple-save-too-much-parameters"), GlobalConstants.MaximumNbSaveWorks));
                        }
                        // If there are duplicates
                        else if (saves.Count != saves.Distinct().Count())
                        {
                            throw new Exception(Translator.GetWordFromTranslation("load-multiple-save-duplicate-selection"));
                        }
                        break;
                    case "load-a-to-b":
                        // For each number, we either add it to the save list or the invalid numbers list
                        List<int> tempSaves = new List<int>();
                        foreach (string s in saveNumbers)
                        {
                            if (!(int.TryParse(s, out int n) && validNumbers.Contains(n)))
                            {
                                invalidNumbers.Add(s);
                            }
                            else
                            {
                                tempSaves.Add(n);
                            }
                        }

                        // If there are invalid numbers
                        if (invalidNumbers.Count > 0)
                        {
                            throw new Exception(string.Format(Translator.GetWordFromTranslation("load-a-to-b-invalid-number"), string.Join(" ", invalidNumbers)));
                        }
                        // If there are too much parameters (or too less)
                        else if (tempSaves.Count != 2)
                        {
                            throw new Exception(Translator.GetWordFromTranslation("load-a-to-b-too-much-parameters"));
                        }
                        // If this is not in the correct order
                        else if (tempSaves[1] < tempSaves[0])
                        {
                            throw new Exception(Translator.GetWordFromTranslation("load-a-to-b-wrong-order"));
                        }
                        // If there are duplicates
                        else if (tempSaves.Count != tempSaves.Distinct().Count())
                        {
                            throw new Exception(Translator.GetWordFromTranslation("load-a-to-b-duplicate-selection"));
                        }
                        else
                        {
                            // We make the 
                            if (tempSaves[1] == tempSaves[0])
                            {
                                saves.Add(tempSaves[0]);
                            }
                            else
                            {
                                saves = Enumerable.Range(tempSaves[0], tempSaves[1] - tempSaves[0] + 1).ToList();
                            }
                        }
                        break;
                    default:
                        saves = validNumbers;
                        break;
                }

                // We load the saves
                is_asynchronous_operation_executing = true;
                LoadSaveWorks(saves);
                while (is_asynchronous_operation_executing)
                {
                    Console.ReadLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                LogHandler.WriteInLog(ex.Message, LogLevel.ERROR);
                GetShellStartErrorMessage();
            }
        }
        #endregion


        private static void MainMenu()
        {
            if(!is_asynchronous_operation_executing)
            {
                Console.Clear();
                Console.WriteLine("░▒▓████████▓▒░░▒▓██████▓▒░ ░▒▓███████▓▒░▒▓█▓▒░░▒▓█▓▒░       ░▒▓███████▓▒░░▒▓██████▓▒░░▒▓█▓▒░░▒▓█▓▒░▒▓████████▓▒░ \r\n░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░      ░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░▒▓█▓▒░░▒▓█▓▒░▒▓█▓▒░        \r\n░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░      ░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░░▒▓█▓▒▒▓█▓▒░░▒▓█▓▒░        \r\n░▒▓██████▓▒░ ░▒▓████████▓▒░░▒▓██████▓▒░ ░▒▓██████▓▒░        ░▒▓██████▓▒░░▒▓████████▓▒░░▒▓█▓▒▒▓█▓▒░░▒▓██████▓▒░   \r\n░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░      ░▒▓█▓▒░  ░▒▓█▓▒░                 ░▒▓█▓▒░▒▓█▓▒░░▒▓█▓▒░ ░▒▓█▓▓█▓▒░ ░▒▓█▓▒░        \r\n░▒▓█▓▒░      ░▒▓█▓▒░░▒▓█▓▒░      ░▒▓█▓▒░  ░▒▓█▓▒░                 ░▒▓█▓▒░▒▓█▓▒░░▒▓█▓▒░ ░▒▓█▓▓█▓▒░ ░▒▓█▓▒░        \r\n░▒▓████████▓▒░▒▓█▓▒░░▒▓█▓▒░▒▓███████▓▒░   ░▒▓█▓▒░          ░▒▓███████▓▒░░▒▓█▓▒░░▒▓█▓▒░  ░▒▓██▓▒░  ░▒▓████████▓▒░ \r\n                                                                                                                 \r\n                                                                                                                 \r\n");
                int choice = UserChoicePicker(Translator.GetWordsFromTranslation(["view-save", "create-save", "edit-save", "delete-save", "load-save", "load-all-saves"], Translator.CurrentLanguage));
                switch (choice)
                {
                    case 0:
                        ViewSaveWorks();
                        break;
                    case 1:
                        CreateSaveWork();
                        break;
                    case 2:
                        EditSaveWork();
                        break;
                    case 3:
                        DeleteSaveWork();
                        break;
                    case 4:
                        LoadSaveWorkInterface();
                        break;
                    case 5:
                        LoadAllSaveWorksInterface();
                        break;
                    default:
                        Console.WriteLine(Translator.GetWordFromTranslation("unknown-command"));
                        Console.ReadLine();
                        break;
                }
            }
            else
            {
                Console.ReadLine();
                MainMenu();
            }
        }

        #region Handling Save Works
        /// <summary>
        /// Function used to display the interface to view the save works.
        /// </summary>
        /// <returns>Returns the number of save works that exist.</returns>
        private static int ViewSaveWorks(bool goToMenuAfterward = true)
        {
            int nbSaveWorks = 0;
            ResultWithStatus<List<SaveWork>> resultFromGetSaveWorks = SaveWorkHandler.GetSavedWorks();
            if (!resultFromGetSaveWorks.Success)
            {
                Console.WriteLine(resultFromGetSaveWorks.Error);
            }
            else
            {
                List<SaveWork> data = resultFromGetSaveWorks.Data;
                nbSaveWorks = data.Count;
                if (data.Count == 0)
                {
                    Console.WriteLine(Translator.GetWordFromTranslation("view-save-interface-no-result-text", Translator.CurrentLanguage));
                }
                else
                {
                    string worksAsString = "\n- " + string.Join("\n- ", data.Select(x => x.ToString()));
                    Console.WriteLine(string.Format(Translator.GetWordFromTranslation("view-save-interface-result-text", Translator.CurrentLanguage), worksAsString));
                }
            }

            if(goToMenuAfterward)
            {
                Console.ReadLine();
                MainMenu();
            }
            return nbSaveWorks;
        }
        /// <summary>
        /// Function used to display the creation of a save works.
        /// </summary>
        private static void CreateSaveWork()
        {
            List<SaveWork> data = SaveWorkHandler.GetSavedWorks().Data;
            List<int> existingSaveNumbers = new List<int>();
            foreach (SaveWork existingWork in data)
            {
                existingSaveNumbers.Add(existingWork.Number);
            }
            List<int> missingValidNumbers = validNumbers.Except(existingSaveNumbers).ToList();
            List<string> missingValidNumbersAsString = missingValidNumbers.Select(n => n.ToString()).ToList();

            if (data.Count >= GlobalConstants.MaximumNbSaveWorks)
            {
                Console.WriteLine(Translator.GetWordFromTranslation("create-save-error-too-much", Translator.CurrentLanguage), GlobalConstants.MaximumNbSaveWorks);
            }
            else
            {
                // We store in a string whatever is displayed in the console
                string renderedData = "";
                string toDisplay = "";

                // We get the data
                toDisplay = Translator.GetWordFromTranslation("create-save-get-number", Translator.CurrentLanguage);
                Console.Write(toDisplay);
                int number = missingValidNumbers[UserChoicePicker(missingValidNumbersAsString, Translator.GetWordFromTranslation("create-save-get-number", Translator.CurrentLanguage))];
                toDisplay += number.ToString();
                Console.WriteLine();
                renderedData += toDisplay + "\n\n";

                toDisplay = Translator.GetWordFromTranslation("create-save-get-name", Translator.CurrentLanguage);
                Console.Write(toDisplay);
                string name = Console.ReadLine() ?? "";
                Console.WriteLine();
                renderedData += toDisplay + name + "\n\n";

                toDisplay = Translator.GetWordFromTranslation("create-save-get-source-folder", Translator.CurrentLanguage);
                Console.Write(toDisplay);
                string sourceFolder = Console.ReadLine() ?? "";
                Console.WriteLine();
                renderedData += toDisplay + sourceFolder + "\n\n";

                toDisplay = Translator.GetWordFromTranslation("create-save-get-dest-folder", Translator.CurrentLanguage);
                Console.Write(toDisplay);
                string destFolder = Console.ReadLine() ?? "";
                Console.WriteLine();
                renderedData += toDisplay + destFolder + "\n\n";

                SaveType type = SaveType.TOTAL;
                toDisplay = Translator.GetWordFromTranslation("create-save-get-type", Translator.CurrentLanguage);
                renderedData += toDisplay;
                if (UserChoicePicker(Translator.GetWordsFromTranslation(["enum-to-string-save-type-total", "enum-to-string-save-type-differential"], Translator.CurrentLanguage), renderedData) == 0)
                {
                    type = SaveType.TOTAL;
                }
                else
                {
                    type = SaveType.DIFFERENTIAL;
                }

                // We create the save work
                SaveWork work = new SaveWork()
                {
                    Number = number,
                    Name = name,
                    SourcePath = sourceFolder,
                    DestPath = destFolder,
                    Type = type,
                };

                // We display the recap and finalize the operation
                renderedData = "";
                toDisplay = string.Format(Translator.GetWordFromTranslation("create-save-get-recap", Translator.CurrentLanguage), work);
                renderedData += toDisplay;
                if (UserChoicePicker(Translator.GetWordsFromTranslation(["confirmation", "cancel"], Translator.CurrentLanguage), renderedData) == 0)
                {
                    // We create the operation
                    SaveWorkCreator saveWorkCreator = new SaveWorkCreator();
                    ResultWithStatus resultFromAdd = saveWorkCreator.LaunchOperation(work);

                    // If it didn't work
                    if (!resultFromAdd.Success)
                    {
                        Console.WriteLine(resultFromAdd.Error);
                    }
                    else
                    {
                        Console.WriteLine(Translator.GetWordFromTranslation("create-save-get-recap-success"));
                    }
                }
                else
                {
                    Console.WriteLine(Translator.GetWordFromTranslation("create-save-get-recap-no"));

                    string confirmationMessage = Translator.GetWordFromTranslation("create-save-get-recap-success");
                    Console.WriteLine(confirmationMessage);
                    LogHandler.WriteInLog(confirmationMessage, work);
                }
            }
            

            Console.ReadLine();
            MainMenu();
        }
        /// <summary>
        /// Function used to display the edition of a save works.
        /// </summary>
        private static void EditSaveWork()
        {
            List<SaveWork> data = SaveWorkHandler.GetSavedWorks().Data;
            if (data.Count < 1)
            {
                Console.WriteLine(Translator.GetWordFromTranslation("edit-save-error-no-save", Translator.CurrentLanguage));
                Console.ReadLine();
                MainMenu();
            }
            else
            {
                List<int> existingSaveNumbers = new List<int>();
                foreach (SaveWork existingWork in data)
                {
                    existingSaveNumbers.Add(existingWork.Number);
                }
                List<string> existingNumbersAsString = existingSaveNumbers.Select(n => n.ToString()).ToList();
                int number = existingSaveNumbers[UserChoicePicker(existingNumbersAsString, Translator.GetWordFromTranslation("edit-save-pick-save", Translator.CurrentLanguage))];

                ResultWithStatus<SaveWork> result = SaveWorkHandler.GetSaveWorkByNumber(number);
                if (!result.Success)
                {
                    Console.WriteLine(result.Error);
                    Console.ReadLine();
                    MainMenu();
                }
                else
                {
                    SaveWork save = result.Data;
                    List<string> codeChoices = new List<string>() { "edit-save-name-choice", "edit-save-sourcepath-choice", "edit-save-destpath-choice", "edit-save-savetype-choice", "cancel" };
                    List<string> userFriendlyAttributeChoices = Translator.GetWordsFromTranslation(codeChoices, Translator.CurrentLanguage);

                    string choice = codeChoices[UserChoicePicker(userFriendlyAttributeChoices, Translator.GetWordFromTranslation("edit-save-pick-attribute", Translator.CurrentLanguage))];

                    switch (choice)
                    {
                        case "edit-save-name-choice":
                            {
                                Console.WriteLine(string.Format(Translator.GetWordFromTranslation("edit-save-choose-new-name"),save.Name));
                                string choosenName = Console.ReadLine() ?? "";
                                save.Name = choosenName;
                            }
                            break;
                        case "edit-save-sourcepath-choice":
                            {
                                Console.WriteLine(string.Format(Translator.GetWordFromTranslation("edit-save-choose-new-sourcepath"),save.SourcePath));
                                string choosenSourcePath = Console.ReadLine() ?? "";
                                save.SourcePath = choosenSourcePath;
                            }
                            break;
                        case "edit-save-destpath-choice":
                            {
                                Console.WriteLine(string.Format(Translator.GetWordFromTranslation("edit-save-choose-new-destpath"),save.DestPath));
                                string choosenDestPath = Console.ReadLine() ?? "";
                                save.DestPath = choosenDestPath;
                            }
                            break;
                        case "edit-save-savetype-choice":
                            {
                                List<string> savetypeChoicesTypesCode = new List<string>() { "total-save", "differential-save"};
                                List<string> userFriendlySavetypeChocies = Translator.GetWordsFromTranslation(savetypeChoicesTypesCode);

                                string userFriendlySaveType;
                                if(save.Type == SaveType.TOTAL)
                                {
                                    userFriendlySaveType = Translator.GetWordFromTranslation("total-save");
                                }
                                else
                                {
                                    userFriendlySaveType = Translator.GetWordFromTranslation("differential-save");
                                }
                                number = UserChoicePicker(userFriendlySavetypeChocies, string.Format(Translator.GetWordFromTranslation("edit-save-choose-new-type"),userFriendlySaveType));
                                if(number == 0)
                                {
                                    save.Type = SaveType.TOTAL;
                                }
                                else
                                {
                                    save.Type = SaveType.DIFFERENTIAL;
                                }
                            }
                            break;
                        case "cancel":
                            {
                                MainMenu();
                            }
                            break;
                        default:
                            {
                                Console.WriteLine(Translator.GetWordFromTranslation("edit-save-choice-attribute-undefined-error"));
                                Console.ReadLine();
                                MainMenu();
                            }
                            break;
                    }
                    ResultWithStatus resultOfSave = SaveWorkHandler.SetSaveWork(save);
                    if (!resultOfSave.Success)
                    {
                        Console.WriteLine(string.Format("edit-save-general-error"),resultOfSave.Error);
                    }
                    else
                    {
                        Console.WriteLine(string.Format(Translator.GetWordFromTranslation("edit-save-confirm-presentable"), save.ToString()));
                    }
                    Console.ReadLine();
                    MainMenu();
                }

            }
        }
        /// <summary>
        /// Function used to display the deletion of a save works.
        /// </summary>
        private static void DeleteSaveWork()
        {
            int nbSaveWorks = ViewSaveWorks(false);
            // If there are save works, we can try to delete one
            if (nbSaveWorks != 0)
            {
                List<SaveWork> data = SaveWorkHandler.GetSavedWorks().Data;
                List<string> prettyData = data.Select(sw => sw.ToString()).ToList();
                int numberSaveToDelete = UserChoicePicker(prettyData, Translator.GetWordFromTranslation("delete-save-pick-save", Translator.CurrentLanguage));

                SaveWork saveToDelete = data[numberSaveToDelete];
                // We display the recap and finalize the operation
                string toDisplay = string.Format(Translator.GetWordFromTranslation("delete-save-get-recap", Translator.CurrentLanguage), saveToDelete.ToString());
                if (UserChoicePicker(Translator.GetWordsFromTranslation(["confirmation", "cancel"], Translator.CurrentLanguage), toDisplay) == 0)
                {
                    // We create the operation
                    SaveWorkDeletor saveWorkDeletor = new SaveWorkDeletor();
                    ResultWithStatus resultFromAdd = saveWorkDeletor.LaunchOperation(saveToDelete);

                    // If it didn't work
                    if (!resultFromAdd.Success)
                    {
                        Console.WriteLine(resultFromAdd.Error);
                    }
                    else
                    {
                        Console.WriteLine(Translator.GetWordFromTranslation("delete-save-get-recap-success", Translator.CurrentLanguage));
                    }
                }
                else
                {
                    Console.WriteLine(Translator.GetWordFromTranslation("delete-save-get-recap-no", Translator.CurrentLanguage));
                }
            }

            Console.ReadLine();
            MainMenu();
        }
        #endregion

        #region Load Saves
        private static async Task LoadAllSaveWorksAsync(List<SaveWork> data)
        {
            // We add the update event
            StateHandler.OnModified += UpdateStateWindow;
            is_asynchronous_operation_executing = true;

            try
            {
                // We prepare all the processes
                List<Task<ResultWithStatus>> processes = new List<Task<ResultWithStatus>>();
                SaveCreator saveCreator = new SaveCreator();
                data = data.OrderBy(x => x.Number).ToList();
                foreach (SaveWork save in data)
                {
                    processes.Add(Task<ResultWithStatus>.Run(() => saveCreator.LaunchOperation(save)));
                }

                // We wait and check if there were any errors during the load
                ResultWithStatus[] results = await Task.WhenAll(processes);
                Console.Clear();
                for (int i = 0; i < results.Length; i++)
                {
                    if (!results[i].Success)
                    {
                        Console.WriteLine($"({data[i].Number}) {data[i].Name} - {results[i].Error}");
                    }
                    else
                    {
                        Console.WriteLine($"({data[i].Number}) {data[i].Name} - {Translator.GetWordFromTranslation("load-save-success")}");
                    }
                }
                Console.WriteLine();
                Console.WriteLine(Translator.GetWordFromTranslation("load-save-final-success"));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                // We remove the update event
                StateHandler.OnModified -= UpdateStateWindow;
                is_asynchronous_operation_executing = false;
            }
        }
        private static void LoadSaveWorks(List<int> saves)
        {
            try
            {
                // We try to get the current saved works
                var resultFromGetSavedWorks = SaveWorkHandler.GetSavedWorks();
                if (!resultFromGetSavedWorks.Success)
                {
                    throw new Exception(resultFromGetSavedWorks.Error);
                }
                List<SaveWork> data = resultFromGetSavedWorks.Data;
                if (data.Count <= 0)
                {
                    throw new Exception(Translator.GetWordFromTranslation("view-save-interface-no-result-text", Translator.CurrentLanguage));
                }

                // We filter the list
                data = data.Where(x => saves.Contains(x.Number)).ToList();
                Task.Run(() => LoadAllSaveWorksAsync(data));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static void LoadSaveWorkInterface()
        {
            try
            {
                // We try to get the current saved works
                var resultFromGetSavedWorks = SaveWorkHandler.GetSavedWorks();
                if (!resultFromGetSavedWorks.Success)
                {
                    throw new Exception(resultFromGetSavedWorks.Error);
                }
                List<SaveWork> data = resultFromGetSavedWorks.Data;
                if (data.Count <= 0)
                {
                    throw new Exception(Translator.GetWordFromTranslation("view-save-interface-no-result-text", Translator.CurrentLanguage));
                }
                data = data.OrderBy(data => data.Number).ToList();

                // We get which save work to use
                List<string> userFriendlyData = new List<string>();
                foreach (SaveWork save in data)
                {
                    userFriendlyData.Add(save.ToString());
                }
                int choosenSave = UserChoicePicker(userFriendlyData) + 1;
                LoadSaveWorks(new List<int>() { choosenSave });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                // We wait to go back to the main menu
                Console.ReadLine();
                MainMenu();
            }
        }

        private static void LoadAllSaveWorksInterface()
        {
            // We wait to go back to the main menu
            List<int> saveIndices = Enumerable.Range(1, GlobalConstants.MaximumNbSaveWorks).ToList();
            LoadSaveWorks(saveIndices);

            Console.ReadLine();
            MainMenu();
        }
        #endregion

        #region Custom Functions
        /// <summary>
        /// Returns the index of a user selected value in an array.
        /// </summary>
        /// <param name="choices">Array of values the user can choose between.</param>
        /// <param name="preText">Optional pre-text to display before the user select form.</param>
        /// <returns></returns>
        private static int UserChoicePicker(List<string> choices, string preText = "")
        {
            if (choices.Count < 1) return 0;

            int menuSelect = 0;
            bool hasSelected = false;
            int choiceIndex = 0;

            while (!hasSelected)
            {
                Console.Clear();
                Console.CursorVisible = false;

                if (string.IsNullOrEmpty(preText))
                {
                    Console.WriteLine(Translator.GetWordFromTranslation("make-your-choice-user-picker", Translator.CurrentLanguage));
                }
                else
                {
                    Console.WriteLine(preText + "\n");
                }

                for (int i = 0; i < choices.Count; i++)
                {
                    if (i == menuSelect)
                    {
                        Console.WriteLine(GREEN + "* --> " + choices[i] + NORMAL);
                    }
                    else
                    {
                        Console.WriteLine(choices[i]);
                    }
                }

                var keyPressed = Console.ReadKey();

                if (keyPressed.Key == ConsoleKey.DownArrow)
                {
                    if (menuSelect != choices.Count - 1)
                    {
                        menuSelect++;
                    }
                    else
                    {
                        menuSelect = 0;
                    }

                }
                else if (keyPressed.Key == ConsoleKey.UpArrow)
                {
                    if (menuSelect >= 1)
                    {
                        menuSelect--;
                    }
                    else
                    {
                        menuSelect = choices.Count - 1;
                    }
                }
                else if (keyPressed.Key == ConsoleKey.Enter)
                {
                    hasSelected = true;
                    choiceIndex = menuSelect;
                }
            }
            Console.Clear();
            return choiceIndex;
        }

        private static readonly object _consoleLock = new object();
        private static void UpdateStateWindow(List<SavedAllProcess> currentProcesses)
        {
            if(currentProcesses.Count > 0)
            {
                lock (_consoleLock)
                {
                    Console.Clear();
                    Console.WriteLine(Translator.GetWordFromTranslation("update-save-process", Translator.CurrentLanguage));
                    string format = "\n- " + string.Join("\n- ", currentProcesses);
                    Console.WriteLine(format);
                    Console.WriteLine();
                }
            }
        }
        #endregion
    }
}
