using Services;
using System.Net.WebSockets;
using System.Text;

namespace WebSocketClientNamespace
{
    public static class WebSocketClientHandler
    {
        private const string serverPort = "8181";
        private const int maxNbAllowedErrors = 10;
        private static bool isConnectedToServer = false;

        private static ClientWebSocket ws = new ClientWebSocket();

        public delegate void OnMessageReceivedFunctions(string message);
        public static event OnMessageReceivedFunctions OnMessageReceivedEvent;

        /// <summary>
        /// Function called to connect to a specific server.
        /// </summary>
        /// <param name="ipAddress">The server's IP Adress.</param>
        /// <param name="port">The port on which the server is listening.</param>HttpRequestException : Aucune connexion n’a pu être établie car l’ordinateur cible l’a expressément refusée. (127.0.0.1:8181)
        public static async Task<ResultWithStatus> ConnectToServer(string ipAddress, string port = serverPort)
        {
            if (isConnectedToServer)
            {
                string error = Translator.GetWordFromTranslation("overview-already-connected");
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus(error);
            }

            Uri serverUri = new Uri($"ws://{ipAddress}:{port}");
            try
            {
                // We try to connect to the server
                ws = new ClientWebSocket();
                await ws.ConnectAsync(serverUri, CancellationToken.None);
                LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-client-connection-success"), $"{ipAddress}:{port}"), LogLevel.INFORMATION);
                isConnectedToServer = true;

                // We start the receive messages process
                ReceiveMessages(ws);
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("web-socket-client-connection-failed"), $"{ipAddress}:{port}", ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus(error);
            }
        }

        /// <summary>
        /// Function called whenever the client receives a new message.
        /// </summary>
        /// <param name="ws">The client web socket.</param>
        private static async Task ReceiveMessages(ClientWebSocket ws)
        {
            try
            {
                int errorCount = 0;
                while (ws.State == WebSocketState.Open)
                {
                    try
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            // We deserialize the received message
                            WebSocketReceiveResult result;
                            do
                            {
                                byte[] buffer = new byte[1024];
                                result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                                memoryStream.Write(buffer, 0, result.Count);
                            }
                            while (!result.EndOfMessage);
                            string message = Encoding.UTF8.GetString(memoryStream.ToArray());

                            // We invoke the function when the message is received
                            if (!string.IsNullOrEmpty(message))
                            {
                                OnMessageReceivedEvent?.Invoke(message);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-client-message-received-failed"), ex.Message), LogLevel.ERROR);
                        errorCount++;

                        if(errorCount > maxNbAllowedErrors)
                        {
                            throw new Exception(Translator.GetWordFromTranslation("web-socket-client-message-received-too-many-errors"));
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-client-message-received-big-failure"), ex.Message), LogLevel.ERROR);
            }
            finally
            {
                ws.Dispose();
            }
        }
    }
}
