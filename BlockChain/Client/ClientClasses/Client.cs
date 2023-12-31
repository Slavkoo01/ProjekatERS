using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses.IClient;

namespace ClientNS.ClientClasses
{
    public class Client //: IClientInitialize, IClientStartMessageLoop, IClientSend
    {
        private Socket socket;
        private EndPoint ep;

        private byte[] buffer_recv;
        private ArraySegment<byte> buffer_recv_segement;

        public static int brOtvorenihKiljenata { set; get; }

        internal void Initialize(IPAddress address, int port)

        {
            buffer_recv = new byte[4096];
            buffer_recv_segement = new(buffer_recv);
            ep = new IPEndPoint(address, port);

            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram,
                ProtocolType.Udp);

            socket.SetSocketOption(SocketOptionLevel.IP,
                SocketOptionName.PacketInformation, true);
            

        private static IClientInitialize clientInitialize = new ClientInitialize();
        private static IClientStartMessageLoop clientStartMessageLoop = new ClientStartMessageLoop();
        private static IClientSend clientSend = new ClientSend();
        private Socket temp_sock;
        public SocketAndEndPoint socketAndEndPoint;
        public void InitializeClient()
        {
            IPAddress address = IPAddress.Loopback;
            int port = 25000;

            socketAndEndPoint = clientInitialize.Initialize(address, port);

        }
        

        public void StartMessageLoop()
        {
            ep = socketAndEndPoint.ep;
            socket = socketAndEndPoint.sock;
            temp_sock = clientStartMessageLoop.StartMessageLoop(socket, ep);

        }

        public async Task Send(byte[] data)
        {
            ep = socketAndEndPoint.ep;
            clientSend.Send(data, temp_sock, ep);     
        }


    }
}
