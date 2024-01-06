using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    internal class StandardMessage
    {
        public static StartMessageProcessor processor = new StartMessageProcessor();

        private static readonly MessagesReceivedAsyncClass messagesReceivedAsyncClass = new MessagesReceivedAsyncClass();

        public static async Task MessageReceivedAsynchronously(byte[] bytes, int byteCount, FinishedSocket fs, EndPoint ep)
        {
            await MessagesReceivedAsyncClass.MessagesRecevedAsync(bytes, byteCount, fs, ep, processor);
        }

    }
}
