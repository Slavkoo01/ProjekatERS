using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    internal class ClientSentClass
    {
        public static void ClientSent(string message)
        {
            string[] podaci = message.Split("|");
            Console.WriteLine($"CLIENT: \"{message}\".");
        }
    }
}
