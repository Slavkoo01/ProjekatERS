using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MinerNS.MinerClasses.IMiner;

namespace MinerNS.MinerClasses
{
    public class MinerSend : IMinerSend
    {
        public async Task Send(byte[] data, Socket sock, EndPoint ep)
        {
            var s = new ArraySegment<byte>(data);
            await sock.SendToAsync(s, SocketFlags.None, ep);

        }
    }
}
