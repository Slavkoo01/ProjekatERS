using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class SocketAndEndPoint
    {
        public Socket sock { get; set; }
        public EndPoint ep { get; set; }

        public SocketAndEndPoint(Socket sock, EndPoint ep)
        {
            this.sock = sock;
            this.ep = ep;
        }
        public SocketAndEndPoint() { }
    }
}
