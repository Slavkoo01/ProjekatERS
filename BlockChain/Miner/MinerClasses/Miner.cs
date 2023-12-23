using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses
{
    public class Miner
    {
        private Socket socket;
        private EndPoint ep;
        private byte[] buffer_recv;
        private ArraySegment<byte> buffer_recv_segement;

        internal void Initialize(IPAddress serverAddress, int serverPort)
        {
            buffer_recv = new byte[4096];
            buffer_recv_segement = new(buffer_recv);
            ep = new IPEndPoint(serverAddress, serverPort);

            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);
        }

        public void StartMessageLoop()
        {
            _ = Task.Run(async () =>
            {
                SocketReceiveMessageFromResult res;
                while (true)
                {
                    res = await socket.ReceiveMessageFromAsync(
                        buffer_recv_segement, SocketFlags.None, ep);
                    Console.WriteLine($"Received message: " +
                        $"\"{Encoding.UTF8.GetString(buffer_recv, 0, res.ReceivedBytes)}\".");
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