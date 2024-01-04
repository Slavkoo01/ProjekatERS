using ClientNS.ClientClasses.IClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses.IClient;

namespace ClientNS.ClientClasses
{
    public class ClientInitialize : IClientInitialize
    {
        private Socket socket;
        private EndPoint ep;
        private byte[] buffer_recv;
        private ArraySegment<byte> buffer_recv_segement;
        public SocketAndEndPoint Initialize(IPAddress address, int port)

        {
           

            buffer_recv = new byte[4096];
            buffer_recv_segement = new(buffer_recv);
            ep = new IPEndPoint(address, port);
            SocketAndEndPoint socketAndEndPoint;

            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram,
            ProtocolType.Udp);

            socket.SetSocketOption(SocketOptionLevel.IP,
                SocketOptionName.PacketInformation, true);

            socketAndEndPoint = new SocketAndEndPoint(socket, ep);

            return socketAndEndPoint;
        }
    }
}
