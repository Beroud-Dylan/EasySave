using Services;
using WebSocketServerNamespace;

namespace Kernel.State
{
    public static class SocketProcessHandler
    {
        private static bool isInit = false;
        private static bool isDestroyed = false;
        static SocketProcessHandler()
        {
            Init();
        }
        public static void Init()
        {
            if (!isInit && !isDestroyed)
            {
                StateHandler.OnModified += SendProcessThroughSocket;
                isInit = true;
            }
        }
        public static void Destroy()
        {
            if (isInit && !isDestroyed)
            {
                StateHandler.OnModified -= SendProcessThroughSocket;
                isDestroyed = true;
            }
        }

        /// <summary>
        /// Function used to send all the current processes activated.
        /// </summary>
        /// <param name="currentProcesses">The list of the current processes activated.</param>
        public static void SendProcessThroughSocket(List<SavedAllProcess> currentProcesses)
        {
            try
            {
                // We try to parse the data into a json string
                var result = SocketHandler.SendMessage(currentProcesses);
                if (!result.Success) { throw new Exception(result.Error); }
            }
            catch(Exception ex)
            {
                LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-process-handling-error"), ex.Message), LogLevel.ERROR);
            }
        }
    }
}
