using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses
{
    internal class FinishedSocket 
    {
        internal Socket socket { get; set; }
        internal EndPoint ep { get; set; }
        internal string socketName { get; set; }
        internal int port { get; set; }

        
        public FinishedSocket(int port, string socketName)
        {
            this.port = port;
            this.socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            this.ep = new IPEndPoint(IPAddress.Any, port);

            socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);

            socket.Bind(ep);

            this.socketName = socketName;

        }

    }
}
