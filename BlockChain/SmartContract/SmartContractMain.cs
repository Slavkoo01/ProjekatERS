using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Text;
using SmartContractNS.SmartContractClasses;

namespace SmartContractNS
{
    public class SmartContractMain
    {
        public static void Main(string[] args)
        {
            var server = new SmartContract();
            server.Initialize();
            server.StartMessageLoopClient();
            server.StartMessageLoopMiner();
            Console.WriteLine("server listening...");          
            Console.ReadLine();
        }
    }
}