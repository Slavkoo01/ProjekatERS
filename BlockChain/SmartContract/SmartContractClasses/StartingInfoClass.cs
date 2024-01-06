using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.ClientReletedClasses;

namespace SmartContractNS.SmartContractClasses
{
    internal class StartingInfoClass
    {
        public static void StartingInfo(string message, StartMessageProcessor processor)
        {

            string[] podaci = message.Split("|");


            Console.WriteLine($"POCETNI MESSAGE CLIENT: \"{message}\".");

            //processor.WriteToFile();
            processor.WriteMessageToFile(message);      //usolidjeno

        }
    }
}
