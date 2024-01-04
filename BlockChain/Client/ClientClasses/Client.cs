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
        private static IClientInitialize clientInitialize = new ClientInitialize();
        private static IClientStartMessageLoop clientStartMessageLoop = new ClientStartMessageLoop();
        private static IClientSend clientSend = new ClientSend();
        private Socket temp_sock;
        public SocketAndEndPoint socketAndEndPoint;
        public int novac {  get; set; }
        public string ID { get; set; }
        public int port { get; set; }
        public Client(int novac, string ID, int port)
        {
            this.novac = novac;
            this.ID = ID;
            this.port = port;
        }
        public void InitializeClient()
        {
            IPAddress address = IPAddress.Loopback;
           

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

        public async Task InitialMessage(string ID, int novac, int port) {
            string pocetni = "pocetni|" + ID + "|" + novac + "|" + port;
            await Send(Encoding.UTF8.GetBytes(pocetni));
        }
    }
}
