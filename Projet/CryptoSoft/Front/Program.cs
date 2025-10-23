using Kernel;
using Services;

namespace Front
{
    public class Program
    {
        public static Mutex mutex = new Mutex(true, "UniqueCryptoSoft");

        public static void Main(string[] args)
        {
            if (!mutex.WaitOne(TimeSpan.Zero, true))
            {
                string error = string.Format(Translator.GetWordFromTranslation("front-crypto-already-opened"));
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                Console.WriteLine(error);
                return;
            }

            try
            {
                // We check if there are enough arguments
                bool isForEncryption = false;
                if (args.Length < 4)
                {
                    throw new Exception(Translator.GetWordFromTranslation("front-crypto-not-valid-command"));
                }
                if (args[0] == "encrypt")
                {
                    isForEncryption = true;
                }
                else if (args[0] == "decrypt")
                {
                    isForEncryption = false;
                }
                else
                {
                    throw new Exception(Translator.GetWordFromTranslation("front-crypto-not-valid-command"));
                }

                // We get the file path
                string sourceFile = args[1];
                string destFile = args[2];

                // We modify the language
                Translator.CurrentLanguage = args[3];

                // We encrypt the file
                ResultWithStatus result;
                if (isForEncryption)
                {
                    result = CryptoHandler.EncryptFile(sourceFile, destFile);
                }
                else
                {
                    result = CryptoHandler.DecryptFile(sourceFile, destFile);
                }

                if (!result.Success) { throw new Exception(result.Error); }
                Console.WriteLine(string.Format(Translator.GetWordFromTranslation("front-success"), sourceFile, destFile));
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("front-error"), ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                Console.WriteLine(error);
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
    }
}
