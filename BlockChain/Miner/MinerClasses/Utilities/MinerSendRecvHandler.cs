using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.Utilities
{
    public class MinerSendRecvHandler
    {
        public static async Task Send(byte[] data, Socket sock, EndPoint ep)
        {
            if(sock == null)
            {
                Console.WriteLine("Nema na koji socket da posalje");
            }
            else
            {
                var s = new ArraySegment<byte>(data);
                await sock.SendToAsync(s, SocketFlags.None, ep);

            }

        }
        public static async Task<SocketReceiveMessageFromResult> RecvFrom(Socket socket, ArraySegment<byte> buffer_recv_segement, EndPoint remoteEndPoint)
        {
            if (socket == null)
            {
                Console.WriteLine("Nema sa kog socketa da primi poruku ");
                return default; // Or another suitable default value
            }

            return await socket.ReceiveMessageFromAsync(buffer_recv_segement, SocketFlags.None, remoteEndPoint);
        }
    }
}
