using SmartContractNS.SmartContractClasses.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    internal class ConnectedClientsListClass : IConnectedClientsList
    {
        public List<InfoClient> ConnectedClientsList(string FilePath)
        {
            Task.Delay(1000);
            string ID = "";
            string novac;
            string port;
            EndPoint ep;
            InfoClient ic = null;
            List<InfoClient> clientsConnected = new List<InfoClient>();

            try
            {
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    while (!reader.EndOfStream)
                    {
                        string[] parts = reader.ReadLine().Split('|');
                        /* foreach(var part in parts) 
                         {
                             Console.WriteLine("PARTS: " + part);
                         }*/
                        // Check if the array has enough elements
                        if (parts.Length >= 4)
                        {
                            ID = parts[1].Trim();
                            novac = parts[2].Trim();
                            port = parts[3].Trim();
                            

                            ic = new InfoClient(ID, novac, port);
                            clientsConnected.Add(ic);
                        }
                        else
                        {
                            Console.WriteLine("Invalid data format in the file.");
                        }
                    }
                    return clientsConnected;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading from file: {ex.Message}");
            }

            return clientsConnected;
        }
    }
}
