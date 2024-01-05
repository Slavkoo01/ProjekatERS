using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;


namespace SmartContractNS.SmartContractClasses
{
    internal class StartMessageProcessor
    {
        private static readonly string FilePath = "../../../../StartMessageLog.txt";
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
        public List<InfoClient> ListOfConnectedClients()
        {
            return connectedClientsList.ConnectedClientsList(FilePath);
        }
    }
}
