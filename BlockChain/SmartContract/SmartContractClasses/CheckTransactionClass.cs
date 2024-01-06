using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses
{
    internal class CheckTransactionClass
    {
        public static bool CheckTransaction(string message, StartMessageProcessor processor)
        {
            List<InfoClient> infoClients = new List<InfoClient>();
            //infoClients = processor.ConnectedClientsList();
            infoClients = processor.ListOfConnectedClients();       //usolidjeno
            string[] podaci = message.Split("|");
            string ID = podaci[1].Trim();
            int port = Int32.Parse(podaci[2].Trim());
            int amount = Int32.Parse(podaci[3].Trim());
            string target = podaci[4].Trim();
            string dateTime = podaci[5].Trim();
            Console.WriteLine($"TRANSACTION MESSAGE CLIENT: \"{message}\".");
            if (infoClients.Count == 0)
            {
                Console.WriteLine("EMPTY");
            }
            foreach (InfoClient infoClient in infoClients)
            {
                Console.WriteLine(infoClient.port);
                Console.WriteLine(infoClient.ID);
                if (infoClient.ID.Equals(target))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
