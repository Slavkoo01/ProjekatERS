using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;


namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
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

        public void UpdateFileAfterTransaction(List<InfoClient> ic)
        {
            // Clear the file before writing
            clearFile.ClearFile(FilePath);

            StringBuilder stringBuilder = new StringBuilder();
            int count = ic.Count;

            for (int i = 0; i < count; i++)
            {
                stringBuilder.Append(ic[i].ToString());

                // Append newline if it's not the last element
                if (i < count - 1)
                {
                    stringBuilder.AppendLine();
                }
            }

            // Write the updated content to the file
            writeToFile.WriteToFile(stringBuilder.ToString(), FilePath);
        }

    }
}
