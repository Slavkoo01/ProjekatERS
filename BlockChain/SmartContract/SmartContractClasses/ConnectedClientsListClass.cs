using SmartContractNS.SmartContractClasses.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses
{
    internal class ConnectedClientsListClass : IConnectedClientsList
    {
        public List<InfoClient> ConnectedClientsList(string FilePath)
        {
            string ID = "";
            string novac;
            string port;
            InfoClient ic = null;
            List<InfoClient> clientsConnected = new List<InfoClient>();
            try
            {
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    while (!reader.EndOfStream)
                    {
                        string[] parts = reader.ReadLine().Split('|');
                        ID = parts[1].Trim();
                        novac = parts[2].Trim();
                        port = parts[3].Trim();

                        ic = new InfoClient(ID, novac, port);
                        clientsConnected.Add(ic);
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
