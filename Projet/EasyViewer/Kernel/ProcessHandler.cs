using System.Text.Json;
using Kernel.DTO;
using Services;
using WebSocketClientNamespace;
namespace Kernel
{
    public static class ProcessHandler
    {
        private static bool _isInitialized = false;
        
        public delegate void UseProcessedDTO(List<SavedAllProcess> savedAllProcesses);
        public static event UseProcessedDTO OnProcessedDTOReceived;

        public const int MinTimeInMillisecondsBeforeUpdatingState = 1;
        private static DateTime lastUpdateLaunched = DateTime.Now;

        static ProcessHandler()
        {
            Init();
        }

        public static void Init()
        {
            if (!_isInitialized)
            {
                WebSocketClientHandler.OnMessageReceivedEvent += HandleReceivedString;
                _isInitialized = true;
            }
        }

        public static void HandleReceivedString(string rawReceivedMessage)
        {
            //All messages received my the WebSocketClientHandler should be able to be deserialized into a list of SavedAllProcess.
            try
            {
                List<SavedAllProcess>? data = JsonSerializer.Deserialize<List<SavedAllProcess>>(rawReceivedMessage);
                if (data != null)
                {
                    if ((DateTime.Now - lastUpdateLaunched).TotalMilliseconds >= MinTimeInMillisecondsBeforeUpdatingState)
                    {
                        OnProcessedDTOReceived?.Invoke(data);
                        lastUpdateLaunched = DateTime.Now;
                    }
                }
                else
                {
                    throw new Exception(string.Format(Translator.GetWordFromTranslation("process-handler-incorrect-data-error"), rawReceivedMessage));
                }
                
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("process-handler-generic-error"), rawReceivedMessage, ex.Message), LogLevel.ERROR);
            }
            
        }
    }
}
