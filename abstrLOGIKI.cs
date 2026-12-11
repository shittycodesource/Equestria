using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace _3_laba_back
{
    public interface IChatLogic
    {
        bool TryRegisterUser(TcpClient client, string name, out string errorMessage);
        string? RemoveUser(TcpClient client);
        string FormatMessage(TcpClient sender, string text);
        string CreateSystemMessage(string text);
        Task BroadcastMessageAsync(string message, TcpClient? excludeClient = null);
        List<string> GetUserList();
    }
}