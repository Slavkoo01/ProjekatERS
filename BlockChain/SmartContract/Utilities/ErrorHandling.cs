using SmartContractNS.SmartContractClasses.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;
using SmartContractNS.SmartContractClasses;

namespace SmartContractNS.Utilities
{
    public static class ErrorHandling
    {
        public static void CheckSocketInitialization(Socket socket, string socketName)
        {
            if (socket == null)
            {
                Console.WriteLine($"{socketName} is not initialized");
                Environment.Exit(1);
            }
            if(socketName == "") {
                Console.WriteLine("Ime socketa je pazan string");
            }
        }


    }
}
