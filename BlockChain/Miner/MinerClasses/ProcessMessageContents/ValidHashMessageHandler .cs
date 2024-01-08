using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.ProcessMessageContents
{
    public class ValidHashMessageHandler : IMessageHandler
    {
        public void Handle(string messageContent, SocketReceiveMessageFromResult res)
        {
            int count = BlockChain.blockChain.Count;

            BlockChain.blockChain.Add(new Block(
                count == 0 ? "NoPreviousHash" : BlockChain.blockChain[count - 1].currentHashID,
                messageContent.Trim()
            ));
        }
    }
}
