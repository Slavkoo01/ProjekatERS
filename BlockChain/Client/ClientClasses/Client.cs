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
    public class Client : IClientInitialize, IClientStartMessageLoop, IClientSend
    {
        private Socket socket;
        private EndPoint ep;       
        
        
        
        public static int novac { get; set; }
        public static string ID { get; set; }
        public static int port { get; set; }
        public Client(int Novac, string IDs, int ports)
        {
            novac = Novac;
            ID = IDs;
            port = ports;
        }
        public Client() { }
        public void InitializeClient()
        {
            ep = new IPEndPoint(IPAddress.Loopback, port);
 
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

            socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);
        }


        public void StartMessageLoop()
        {
            ClientStartMessageLoop.StartMessageLoop(socket, ep);

        }

        public async Task Send(byte[] data)
        {

            ClientSendRecvHandler.Send(data, socket, ep);
        }
        
        public async Task InitialMessage(string ID, int novac, int port) {
            string pocetni = "pocetni|" + ID + "|" + novac + "|" + port;
            await Send(Encoding.UTF8.GetBytes(pocetni));
        }
    }
}
