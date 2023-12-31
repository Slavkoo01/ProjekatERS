using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MinerNS.MinerClasses;
using MinerNS.InstanceHandlerMiner;
namespace MinerNS
{
    public class MinerMain
    {
        static async Task Main(string[] args)
        {
            try
            {
                int port = InstanceHandlerMiner.InstanceHandlerMiner.ReadPort();
                Console.WriteLine($"Port: {port}");

                Console.WriteLine("\t\t\t\t\t\t\t<<<<MINER>>>>");
                var client = new Miner();
                client.Initialize(IPAddress.Loopback, 25001);
                client.StartMessageLoop();
                do
                {
                    Console.WriteLine("Unesite poruku");
                    string userInput = Console.ReadLine();
                    await client.Send(Encoding.UTF8.GetBytes(userInput));
                } while (true);


            }
            catch (Exception ex) { }

        }
    }
}
