using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Text;
using SmartContractNS.SmartContractClasses;
using SmartContractNS.InstancesHandler;
namespace SmartContractNS
{
    public class SmartContractMain
    {
        public static void Main(string[] args)
        {
            //InstanceHandler.WriteToFile();
            string FilePath = "../../../../InstanceLog.txt";
            InstanceHandler.WritingIntoAFile(FilePath);     //usolidjeno
            var server = new SmartContract();
            server.Initialize();
            server.StartAsync();
            server.MinerCompetition();
            ConsoleMessageHandler.ServerIsListening();
            do
            {
                ConsoleMessageHandler.ListOfAvailableCommands();
                string userInput = Console.ReadLine()!;
                if(userInput != null)
                {
                server.Commands(userInput);
                }
                else
                {
                    Console.WriteLine("UserInput is Null");
                }
            } while (true);
        }
    }
}