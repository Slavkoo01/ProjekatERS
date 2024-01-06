using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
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
            int port = int.Parse(podaci[2].Trim());
            int amount = int.Parse(podaci[3].Trim());
            string target = podaci[4].Trim();
            string dateTime = podaci[5].Trim();
            Console.WriteLine($"TRANSACTION MESSAGE CLIENT: \"{message}\".");
            if (infoClients.Count == 0)
            {
                Console.WriteLine("EMPTY");
                return false;
            }

            int i = 0;
            for (; i < infoClients.Count; i++)
            {
                if (infoClients[i].ID.Equals(ID) && port == infoClients[i].port)
                {

                    break;
                }
            }

            foreach (InfoClient infoClient in infoClients)
            {

                if (infoClient.ID.Equals(target) && amount <= infoClients[i].novac)
                {
                    GlobalData.targetPort = infoClient.port;
                    infoClient.novac = infoClient.novac + amount;
                    infoClients[i].novac = infoClients[i].novac - amount;
                    processor.UpdateFileAfterTransaction(infoClients);
                    return true;
                }

            }
            return false;
        }
    }
}
