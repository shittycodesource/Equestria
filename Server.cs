using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace _3_laba_back
{
    public class Server
    {
        private readonly int port = 6767;
        private TcpListener listener;
        private readonly IChatLogic chatLogic;

        public Server(IChatLogic logic)
        {
            chatLogic = logic;
        }

        public async Task StartAsync()
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"[СЕРВЕР] Успешно запущен на порту {port}. Ждем клиентов...");

            try
            {
                while (true)
                {
                    TcpClient client = await listener.AcceptTcpClientAsync();
                    string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
                    Console.WriteLine($"[СЕТЬ] Подключился новый клиент. IP: {clientIp}");
                    _ = Task.Run(() => HandleClientAsync(client));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ОШИБКА СЕТИ] {ex.Message}");
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            StreamReader reader = new StreamReader(stream, Encoding.UTF8);
            StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
            string userName = null;

            try
            {
                string nameRequest = await reader.ReadLineAsync();

                if (!chatLogic.TryRegisterUser(client, nameRequest, out string error))
                {
                    await writer.WriteLineAsync(error);
                    client.Close();
                    return;
                }

                userName = nameRequest.Trim();
                Console.WriteLine($"[СЕРВЕР] {userName} вошел в чат.");

                string joinMsg = chatLogic.CreateSystemMessage($"{userName} присоединился.");
                await chatLogic.BroadcastMessageAsync(joinMsg);
                await chatLogic.BroadcastMessageAsync($"USER_LIST: {string.Join(", ", chatLogic.GetUserList())}");

                while (true)
                {
                    string message = await reader.ReadLineAsync();
                    if (message == null) break;

                    string formattedMsg = chatLogic.FormatMessage(client, message);
                    Console.WriteLine(formattedMsg);
                    await chatLogic.BroadcastMessageAsync(formattedMsg);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ОШИБКА КЛИЕНТА] {ex.Message}");
            }
            finally
            {
                string? removedName = chatLogic.RemoveUser(client);
                if (removedName != null)
                {
                    Console.WriteLine($"[СЕРВЕР] {removedName} покинул чат.");
                    string leaveMsg = chatLogic.CreateSystemMessage($"{removedName} покинул чат.");
                    await chatLogic.BroadcastMessageAsync(leaveMsg);
                    await chatLogic.BroadcastMessageAsync($"USER_LIST: {string.Join(", ", chatLogic.GetUserList())}");
                }
                client.Close();
            }
        }
    }
}