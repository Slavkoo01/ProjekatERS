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
        private Socket socket { get; set; }
        private EndPoint ep;
        private static IClientInitialize clientInitialize = new ClientInitialize();
        
        private static IClientSend clientSend = new ClientSendRecvHandler();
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
        private readonly ITestInitialize testInitialize;
        public Client(int novac, string ID, int port, ITestInitialize testInitialize)
        {
            this.novac = novac;
            this.ID = ID;
            this.port = port;
            this.testInitialize = testInitialize;
        }

        public Client() { }
        public void InitializeClient()
        {
            IPAddress address = IPAddress.Loopback;

            
            socketAndEndPoint = clientInitialize.Initialize(address, port);
            if(socketAndEndPoint != null)
            {
                Console.WriteLine("Socket se inizijalizovao.");
                ep = socketAndEndPoint.ep;
                socket = socketAndEndPoint.sock;
            }
            else
            {
                Console.WriteLine("Socket se nije incijalizova, on je null");
            }
        }


        public void StartMessageLoop()
        {
            if(socket == null)
            {
                Console.WriteLine("Socket u StartMessageLoop je null, dzaba smo krecili");
            }
            else
            {
                ClientStartMessageLoop.StartMessageLoop(socket,ep);
            }

        }

        public async Task Send(byte[] data)
        {
            if(socket == null)
            {
                Console.WriteLine("Socket u Send je null, dzaba smo krecili");
            }
            else
            {
                await clientSend.Send(data, socket, ep);
            }
        }

        public async Task InitialMessage(string ID, int novac, int port) {
            string pocetni = "pocetni|" + ID + "|" + novac + "|" + port;
            if(novac <= 0)
            {
                Console.WriteLine("Klijent nece bas da pocinje bez imalo novca, nebi imalo smisla");
            }
            else
            {
                await Send(Encoding.UTF8.GetBytes(pocetni));
            }
        }
    }
}
