using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.ProcessMessageContents
{
    internal interface IMessageHandler
    {
        void Handle(string messageContent, SocketReceiveMessageFromResult res);
    }
}
