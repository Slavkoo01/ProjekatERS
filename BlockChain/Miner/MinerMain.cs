using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MinerNS.MinerClasses;

namespace MinerNS
{
    public class MinerMain
    {
        static async Task Main(string[] args)
        {
            try
            {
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
