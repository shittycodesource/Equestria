using System.Threading.Tasks;

namespace _3_laba_back
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Server myServer = new Server();
            await myServer.StartAsync();
        }
    }
}