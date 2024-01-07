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


                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\t\t\t\t\t\t\t<<<<MINER>>>>");
                Console.ResetColor();
                Console.WriteLine("Unesite ID Minera: ");
                string ID = Console.ReadLine()!;
                var miner = new Miner(ID, port);
                
                ConsoleMessageHandler.ClearCommand();
               

                miner.InitializeMiner();

                miner.StartMessageLoop();

                miner.InitialMessage();
                do
                {
                    ConsoleMessageHandler.ListOfAvalableCommands();
                    string userInput = Console.ReadLine()!;
                    if (userInput != null)
                    {
                    miner.Command(userInput);
                    }
                    else
                    {
                        throw new Exception("userInput is null");
                    }

                    
                } while (true);


            }
            catch (Exception) { }

        }
    }
}
