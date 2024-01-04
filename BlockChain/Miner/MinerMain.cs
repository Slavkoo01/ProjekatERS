using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MinerNS.MinerClasses;
using MinerNS.InstanceHandlerMiner;
using System.Net.Sockets;



namespace MinerNS
{
    public class MinerMain
    {
        static async Task Main(string[] args)
        {
        await Task.Delay(1000);
            try
            {
                int port = InstanceHandlerMiner.InstanceHandlerMiner.ReadPort();
                Console.WriteLine($"Port: {port}");

                Console.WriteLine("\t\t\t\t\t\t\t<<<<MINER>>>>");

                var miner = new Miner(port);
                miner.InitializeMiner();

                miner.StartMessageLoop();
                do
                {
                    Console.WriteLine("Unesite poruku");
                    string userInput = Console.ReadLine();
                    await miner.Send(Encoding.UTF8.GetBytes(userInput));
                } while (true);


            }
            catch (Exception ex) { }

        }
    }
}
