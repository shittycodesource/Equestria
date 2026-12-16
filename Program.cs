using System.Threading.Tasks;

namespace _3_laba_back
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            IChatLogic logic = new Logic();
            Server myServer = new Server(logic);
            await myServer.StartAsync();
        }
    }
}