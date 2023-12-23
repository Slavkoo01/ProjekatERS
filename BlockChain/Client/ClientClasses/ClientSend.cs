using ClientNS.ClientClasses.IClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class ClientSend : IClientSend
    {
        public async Task Send(byte[] data, Socket sock, EndPoint ep)
        {
            var s = new ArraySegment<byte>(data);
            await sock.SendToAsync(s, SocketFlags.None, ep);  

        }
    }
}
