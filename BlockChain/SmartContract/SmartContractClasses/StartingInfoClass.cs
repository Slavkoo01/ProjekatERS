using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.ClientReletedClasses;

namespace SmartContractNS.SmartContractClasses
{
    internal class StartingInfoClass
    {
        public static void StartingInfo(string message, StartMessageProcessor processor,EndPoint ep)
        {
            
            string[] podaci = message.Split("|");
            SmartContract.recepients.Add(new InfoClient(podaci[1], podaci[2], podaci[3],ep));

            Console.WriteLine($"POCETNI MESSAGE CLIENT: \"{message}\".");

            //processor.WriteToFile();
            processor.WriteMessageToFile(message);      //usolidjeno

        }
    }
}
