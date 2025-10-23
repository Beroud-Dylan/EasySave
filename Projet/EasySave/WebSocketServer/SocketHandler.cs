using Fleck;
using Services;
using System.Text.Json;

namespace WebSocketServerNamespace
{
    public static class SocketHandler
    {
        public delegate void OnMessageReceivedFunctions(string message);
        public static event OnMessageReceivedFunctions OnMessageReceivedEvent;

        private static List<IWebSocketConnection> clients = new List<IWebSocketConnection>();
        private static object clientsLock = new object();


        private static bool isServerLaunched = false;
        public static string AllowedIPAdresses { get; set; } = "0.0.0.0"; // All IP Adresses are allowed
        public static string ListeningPort { get; set; } = "8181";

        static SocketHandler()
        {
            LaunchServer();
        }

        public static void LaunchServer()
        {
            if (!isServerLaunched)
            {
                WebSocketServer server = new WebSocketServer($"ws://{AllowedIPAdresses}:{ListeningPort}");
                server.Start(socket =>
                {
                    socket.OnOpen = () =>
                    {
                        OnClientConnected(socket);
                    };

                    socket.OnClose = () =>
                    {
                        OnClientDisconnected(socket);
                    };

                    socket.OnMessage = OnMessageReceived;
                });

                isServerLaunched = true;
            }
        }

        /// <summary>
        /// Function called whenever a client is connected.
        /// </summary>
        /// <param name="socket">The client information</param>
        private static void OnClientConnected(IWebSocketConnection socket)
        {
            try
            {
                lock (clientsLock)
                {
                    if (!clients.Contains(socket))
                    {
                        clients.Add(socket);
                        LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-server-client-connection"), $"{socket.ConnectionInfo.ClientIpAddress}:{socket.ConnectionInfo.ClientPort}"), Services.LogLevel.INFORMATION);
                    }
                }
            }
            catch(Exception ex)
            {
                LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-server-client-connection-failed"), ex.Message), Services.LogLevel.ERROR);
            }
        }
        /// <summary>
        /// Function called whenever a client is connected.
        /// </summary>
        /// <param name="socket">The client information</param>
        private static void OnClientDisconnected(IWebSocketConnection socket)
        {
            try
            {
                lock (clientsLock)
                {
                    if (clients.Contains(socket))
                    {
                        // We unsubscribe from the events
                        socket.OnOpen = null;
                        socket.OnClose = null;
                        socket.OnMessage = null;

                        // We remove the client
                        clients.Remove(socket);
                        LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-server-client-disconnection"), $"{socket.ConnectionInfo.ClientIpAddress}:{socket.ConnectionInfo.ClientPort}"), Services.LogLevel.INFORMATION);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-server-client-disconnection-failed"), $"{socket.ConnectionInfo.ClientIpAddress}:{socket.ConnectionInfo.ClientPort}", ex.Message), Services.LogLevel.ERROR);
            }
        }

        /// <summary>
        /// Function called whenever a message is received.
        /// </summary>
        /// <param name="message">The message received.</param>
        private static void OnMessageReceived(string message)
        {
            try
            {
                OnMessageReceivedEvent?.Invoke(message);
                LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-server-message-received"), message), Services.LogLevel.INFORMATION);
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("web-socket-server-message-received-failed"), message, ex.Message), Services.LogLevel.ERROR);
            }
        }

        /// <summary>
        /// Function used to send a message to all the connected clients.
        /// </summary>
        public static ResultWithStatus SendMessage(string message)
        {
            try
            {
                // We send the message to each client
                lock (clientsLock)
                {
                    foreach (IWebSocketConnection client in clients)
                    {
                        client.Send(message);
                    }
                    return new ResultWithStatus();
                }
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("web-socket-server-message-sent-failed"), message, ex.Message);
                LogHandler.WriteInLog(error, Services.LogLevel.ERROR);
                return new ResultWithStatus(error);
            }

        }
        public static ResultWithStatus SendMessage<T>(T data)
        {
            try
            {
                string jsonData = JsonSerializer.Serialize(data);
                return SendMessage(jsonData);
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("web-socket-server-message-sent-failed"), data.ToString(), ex.Message);
                LogHandler.WriteInLog(error, Services.LogLevel.ERROR);
                return new ResultWithStatus(error);
            }
        }
    }
}
