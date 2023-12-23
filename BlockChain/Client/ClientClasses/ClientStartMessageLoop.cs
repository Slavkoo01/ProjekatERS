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
    public class ClientStartMessageLoop : IClientStartMessageLoop
    {

        private byte[] buffer_recv;
        private ArraySegment<byte> buffer_recv_segement;
        public Socket StartMessageLoop(Socket s, EndPoint ep)
        {
            if (s == null)
            {
                Console.WriteLine("StartMessageLoop: Client is not initialized. Call Initialize method first.");
                return s;
            }
            _ = Task.Run(async () =>
            {
                SocketReceiveMessageFromResult res;
                while (true)
                {
                    //Console.WriteLine("uso u while u ClientStartMessageLoop");
                    res = await s.ReceiveMessageFromAsync(
                        buffer_recv_segement, SocketFlags.None, ep);
                    Console.WriteLine($"Received message: " +
                        $"\"{Encoding.UTF8.GetString(buffer_recv,
                                0, res.ReceivedBytes)}\".");

                }
            });
            return s;
        }
    }
}
