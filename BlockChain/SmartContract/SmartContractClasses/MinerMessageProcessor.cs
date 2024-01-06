using SmartContractNS.SmartContractClasses.ClientReletedClasses;
using SmartContractNS.SmartContractClasses.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses
{
    internal class MinerMessageProcessor
    {
        private static readonly string FilePath = "../../../../StartMessageMinerLog.txt";
        private static readonly IWriteToFile writeToFile = new WriteToFileClass();
        private static readonly IClearFile clearFile = new ClearFileClass();
        private static readonly IConnectedClientsList connectedClientsList = new ConnectedClientsListClass();
        public void WriteMessageToFile(string startMessage)
        {
            writeToFile.WriteToFile(startMessage, FilePath);
        }
        public void ClearMessageFile()
        {
            clearFile.ClearFile(FilePath);
        }
        public List<InfoMiner> ConnectedClientsList()
        {
            Task.Delay(1000);
            string ID = "";
            string port;
            InfoMiner im = null;
            List<InfoMiner> minersConnected = new List<InfoMiner>();

            try
            {
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    while (!reader.EndOfStream)
                    {
                        string[] parts = reader.ReadLine().Split('|');
                         /*foreach(var part in parts) 
                         {
                             Console.WriteLine("PARTS: " + part);
                         }*/
                        // Check if the array has enough elements
                        if (parts.Length >= 3)
                        {
                            ID = parts[1].Trim();
                            port = parts[2].Trim();

                            im = new InfoMiner(ID, port);
                            
                            minersConnected.Add(im);
                        }
                        else
                        {
                            Console.WriteLine("Invalid data format in the file.");
                        }
                    }
                    return minersConnected;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading from file: {ex.Message}");
            }

            return minersConnected;
        }


    }
}
