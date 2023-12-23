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

                var miner = new Miner();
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
