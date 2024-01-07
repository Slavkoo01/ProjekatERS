using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.ProcessMessageContents
{
    public class ValidatedBlockMessageHandler : IMessageHandler
    {
        public void Handle(string messageContent, SocketReceiveMessageFromResult res)
        {
            ConsoleMessageHandler.SuccessfullBlockValidation();

            Miner.BitCoinAmount += 20;
        }
    }
}
