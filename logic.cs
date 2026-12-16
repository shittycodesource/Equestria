using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace _3_laba_back
{
    public class Logic : IChatLogic
    {
        private readonly Dictionary<TcpClient, string> clients = new();
        private readonly object lockObj = new();

        public bool TryRegisterUser(TcpClient client, string NameClient, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(NameClient))
            {
                errorMessage = "ERROR: Имя не может быть пустым.";
                return false;
            }

            string userName = NameClient.Trim();

            lock (lockObj)
            {
                if (clients.ContainsValue(userName))
                {
                    errorMessage = "ERROR: Это имя уже занято.";
                    return false;
                }

                clients.Add(client, userName);
            }

            return true;
        }

        public string? RemoveUser(TcpClient client)
        {
            lock (lockObj)
            {
                if (clients.TryGetValue(client, out string? userName))
                {
                    clients.Remove(client);
                    return userName;
                }
            }
            return null;
        }

        public string FormatMessage(TcpClient sender, string text)
        {
            string senderName = "Неизвестный";

            lock (lockObj)
            {
                if (clients.ContainsKey(sender))
                {
                    senderName = clients[sender];
                }
            }

            string time = DateTime.Now.ToString("HH:mm:ss");

            return $"[{time}] {senderName}: {text}";
        }

        public string CreateSystemMessage(string text)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            return $"[{time}] СИСТЕМА: {text}";
        }

        public async Task BroadcastMessageAsync(string message, TcpClient? excludeClient = null)
        {
            List<TcpClient> clientsToRemove = new();

            List<KeyValuePair<TcpClient, string>> currentClients;
            lock (lockObj)
            {
                currentClients = new List<KeyValuePair<TcpClient, string>>(clients);
            }

            foreach (var kvp in currentClients)
            {
                TcpClient client = kvp.Key;

                if (client == excludeClient) continue;

                try
                {
                    NetworkStream stream = client.GetStream();
                    StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                    await writer.WriteLineAsync(message);
                }
                catch
                {
                    clientsToRemove.Add(client);
                }
            }

            if (clientsToRemove.Count > 0)
            {
                lock (lockObj)
                {
                    foreach (var deadClient in clientsToRemove)
                    {
                        clients.Remove(deadClient);
                        deadClient.Close();
                    }
                }
            }
        }
        public List<string> GetUserList()
        {
            lock (lockObj)
            {
                return new List<string>(clients.Values);
            }
        }
    }
}