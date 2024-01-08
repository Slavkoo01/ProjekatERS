using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.IMiner
{
    public interface IMinerSend
    {
        Task Send(byte[] data, Socket socket, EndPoint ep);

    }
}
