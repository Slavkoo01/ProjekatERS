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
            InstanceHandler.WriteToFile();
            var server = new SmartContract();
            server.Initialize();
            server.Start();

            Console.WriteLine("server listening...");          
            Console.ReadLine();
        }
    }
}