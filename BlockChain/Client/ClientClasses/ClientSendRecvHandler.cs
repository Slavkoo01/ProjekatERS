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
    public class ClientSendRecvHandler : IClientSend
    {
        public async Task Send(byte[] data, Socket sock, EndPoint ep)
        {
            var s = new ArraySegment<byte>(data);
            await sock.SendToAsync(s, SocketFlags.None, ep);  

        }
        public static async Task<SocketReceiveMessageFromResult> RecvFrom(Socket socket, ArraySegment<byte> buffer_recv_segement, EndPoint remoteEndPoint)
        {
            return await socket.ReceiveMessageFromAsync(buffer_recv_segement, SocketFlags.None, remoteEndPoint);

        }
    }
}
