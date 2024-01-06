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
        await Task.Delay(3000);
            try
            {
                int port = InstanceHandlerMiner.InstanceHandlerMiner.ReadPort();
                Console.WriteLine($"Port: {port}");

                Console.WriteLine("\t\t\t\t\t\t\t<<<<MINER>>>>");
                Console.WriteLine("Unesite ID minera");
                string ID = Console.ReadLine();

                var miner = new Miner(ID, port);

                miner.InitializeMiner();

                miner.StartMessageLoop();

                miner.InitialMessage();
                do
                {
                    Console.WriteLine("Unesite komandu");
                    string userInput = Console.ReadLine();
                    miner.Command(userInput);

                    //await miner.Send(Encoding.UTF8.GetBytes(userInput));
                } while (true);


            }
            catch (Exception ex) { }

        }
    }
}
