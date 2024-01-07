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
            Console.WriteLine("server listening...");
            do
            {
                Console.WriteLine("Unesite komandu: ledger, clients, miners, refresh");
                string userInput = Console.ReadLine();
                server.Commands(userInput);
            } while (true);
        }
    }
}