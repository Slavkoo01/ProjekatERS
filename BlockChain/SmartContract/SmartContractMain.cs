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
            InstanceHandler.WritingIntoAFile();     //usolidjeno
            var server = new SmartContract();
            server.Initialize();
            server.StartAsync();

            Console.WriteLine("server listening...");
            do
            {
                Console.WriteLine("Unesite komandu");
                string userInput = Console.ReadLine();
                server.Refresh(userInput);
            } while (true);
        }
    }
}