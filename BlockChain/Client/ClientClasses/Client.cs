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
        private Socket? socket;
        private EndPoint? ep;       
        public static int novac { get; set; }
        public static string? ID { get; set; }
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
            if(socket != null )
            {
                Console.WriteLine("Socket se inizijalizovao.");
            socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);
            }

        }


        public void StartMessageLoop()
        {
            if(socket == null || ep == null)
            {
                Console.WriteLine("Socket u StartMessageLoop je null, dzaba smo krecili");
            }
            else
            {
                ClientStartMessageLoop.StartMessageLoop(socket, ep);

            }
            
        }

        public Task Send(byte[] data)
        {
            if(socket == null || ep == null)
            {
                Console.WriteLine("Socket u Send je null, dzaba smo krecili");
            }
            else
            {
                ClientSendRecvHandler.Send(data, socket, ep);

            }
            return Task.CompletedTask;
        }
        
        public async Task InitialMessage(string ID, int novac, int port) {
            if(novac <= 0)
            {
                Console.WriteLine("Klijent nece bas da pocinje bez imalo novca, nebi imalo smisla");
            }
            else
            {
                string pocetni = "pocetni|" + ID + "|" + novac + "|" + port;
                await Send(Encoding.UTF8.GetBytes(pocetni));
            }
        }
    }
}
