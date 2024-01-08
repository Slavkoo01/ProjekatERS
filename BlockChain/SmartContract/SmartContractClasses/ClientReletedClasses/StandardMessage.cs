using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using SmartContractNS.Utilities;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    public class StandardMessage
    {
       

        private static readonly MessagesReceivedAsyncClass messagesReceivedAsyncClass = new MessagesReceivedAsyncClass();

        public static async Task MessageReceivedAsynchronously(byte[] bytes, int byteCount, FinishedSocket fs, EndPoint ep)
        {
            if (byteCount <= 0)
            {
                Console.WriteLine("Broj bajtova u poslatoj poruci nije pozitivan broj");
            }
            else
            {
                await MessagesReceivedAsyncClass.MessagesRecevedAsync(bytes, byteCount, fs, ep);

            }
        }

    }
}
