using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class Client
    {
        //public const int PORT = 5000;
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
            brOtvorenihKiljenata++;
        }
        public void StartMessageLoop()
        {
            if (socket == null)
            {
                Console.WriteLine("Client is not initialized. Call Initialize method first.");
                return;
            }
            _ = Task.Run(async () =>
            {
                SocketReceiveMessageFromResult res;
                while (true)
                {
                    res = await socket.ReceiveMessageFromAsync(
                        buffer_recv_segement, SocketFlags.None, ep);
                    Console.WriteLine($"Received message: " +
                        $"\"{Encoding.UTF8.GetString(buffer_recv,
                                0, res.ReceivedBytes)}\".");

                }
            });
        }
        public async Task Send(byte[] data)
        {
            var s = new ArraySegment<byte>(data);
            await socket.SendToAsync(s, SocketFlags.None, ep);
            
        }

    }
}
