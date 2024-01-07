using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses;

namespace ClientNS.ClientClasses.Utilities
{
    internal class MessageProcessor
    {
        public static void ProcessMessage(string message)
        {
            if (message.Equals("Successful Transaction"))
            {
                Client.novac = Client.novac - GlobalData.amount;
            }
            else if (message.Contains("Dobili ste: "))
            {
                string[] podaci = message.Split(":");
                Client.novac = Client.novac + int.Parse(podaci[1].Trim());
            }

            ConsoleMessagesHandler.SuccessfullTransactionOrYouRecieved(message);
        }
    }
}
