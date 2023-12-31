using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Net;

namespace ClientNS.ClientClasses.IClient
{
    public interface IClientSend
    {
        Task Send(byte[] data, Socket socket, EndPoint ep);
    }
}
