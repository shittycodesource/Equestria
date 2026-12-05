using System;
using System.Collections.Generic;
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

        public async Task StartAsync()
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"[СЕРВЕР] Успешно запущен на порту {port}");

            try
            {
                while (true)
                {
                    TcpClient client = await listener.AcceptTcpClientAsync();
                    string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
                    Console.WriteLine($"типчик подключился IP: {clientIp}");
                }

            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
            }
        }

    }
}
