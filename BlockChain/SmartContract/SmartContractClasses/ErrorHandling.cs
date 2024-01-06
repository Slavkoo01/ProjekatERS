using SmartContractNS.SmartContractClasses.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;



namespace SmartContractNS.SmartContractClasses
{
    internal static class ErrorHandling 
    {
        public static void CheckSocketInitialization(Socket socket, string socketName)
        {
            if (socket == null)
            {
                SocketErrorInitializeClass.SocketErrorInitialize(socketName);
                Environment.Exit(1);
            }
        }

        
    }
}
