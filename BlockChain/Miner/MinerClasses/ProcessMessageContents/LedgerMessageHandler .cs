using MinerNS.MinerClasses.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.ProcessMessageContents
{
    public class LedgerMessageHandler : IMessageHandler
    {
        public LedgerMessageHandler() { }
        public void Handle(string messageContent, SocketReceiveMessageFromResult res)
        {
            string rawHash = Hashing_Function.ComputeSha256Hash(messageContent);
            ConsoleMessageHandler.RawHash(rawHash);
            string validHash = MatematickiZadatakClass.MatematickiZadatak(rawHash);
            if(Miner.socket != null && res.RemoteEndPoint != null)
            {
            MinerSendRecvHandler.Send(Encoding.UTF8.GetBytes("hash|" + validHash), Miner.socket, res.RemoteEndPoint);

            }
            else
            {
                throw new Exception("socket and res.RemoteEndpoint are null");
            }
        }

    }
}
