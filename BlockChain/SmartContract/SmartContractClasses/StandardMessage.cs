using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace SmartContractNS.SmartContractClasses
{
    internal class StandardMessage
    {
        public static StartMessageProcessor processor = new StartMessageProcessor();
        
        public static async Task MessagesRecevedAsync(byte[] bytes, int byteCount, FinishedSocket fs, EndPoint ep) 
        {
            string message = Encoding.UTF8.GetString(bytes, 0, byteCount);
            string[] podaci = message.Split("|");
            if (podaci[0].Equals("pocetni"))
            {
                StartingInfo(message);
            }
            else if (podaci[0].Equals("trans")) 
            {
                Console.WriteLine("TRANSAKCIJA:");
               
                if (CheckTransaction( message))
                {
                    await SendRecvHandler.SendTo(fs.socket, ep, Encoding.UTF8.GetBytes("Successful Transaction"));
                    Console.WriteLine("TRUE:");
                }
                else
                {
                     SendRecvHandler.SendTo(fs.socket, ep, Encoding.UTF8.GetBytes("Failed Transaction"));
                    Console.WriteLine("FALSE:");
                }

            }
            else
            {
                ClientSent(message);
            }
        }
        public static void ClientSent(string message)
        { 
            string[] podaci = message.Split("|");
            Console.WriteLine($"CLIENT: \"{message}\".");                                  
        }

        public static void StartingInfo(string message) 
        {

            string[] podaci = message.Split("|");

            
            Console.WriteLine($"POCETNI MESSAGE CLIENT: \"{message}\".");

            processor.WriteToFile(message);

        }

        public static bool CheckTransaction(string message)
        {
            List<InfoClient> infoClients = new List<InfoClient> ();
            infoClients = processor.ConnectedClientsList();
            string[] podaci = message.Split("|");
            string ID = podaci[1].Trim();
            int port = Int32.Parse(podaci[2].Trim());
            int amount = Int32.Parse(podaci[3].Trim());
            string target = podaci[4].Trim();
            string dateTime = podaci[5].Trim();
            Console.WriteLine($"TRANSACTION MESSAGE CLIENT: \"{message}\".");
            if(infoClients.Count == 0)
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

        public static void MinerSent(byte[] bytes, int byteCount)
        {
            string message = Encoding.UTF8.GetString(bytes, 0, byteCount);

            Console.WriteLine($"MINER: \"{message}\".");
        }

        public static void SocketErrorInitialize(string socket)
        {
            Console.WriteLine($"{socket} is not initialized");
        }
    }
}
