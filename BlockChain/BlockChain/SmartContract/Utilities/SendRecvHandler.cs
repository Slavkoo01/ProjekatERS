using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace SmartContractNS.Utilities
{
    public class SendRecvHandler
    {
        public static async Task SendTo(Socket socket, EndPoint recipient, byte[] data)
        {
            if(socket == null)
            {
                Console.WriteLine("Socket je null");
            }
            else
            {
                var s = new ArraySegment<byte>(data);

                await socket.SendToAsync(s, SocketFlags.None, recipient);

            }

        }

        public static async Task<SocketReceiveMessageFromResult> RecvFrom(Socket socket, ArraySegment<byte> buffer_recv_segement, EndPoint remoteEndPoint)
        {
            return await socket.ReceiveMessageFromAsync(buffer_recv_segement, SocketFlags.None, remoteEndPoint);

        }
    }
}
