using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;


namespace ClientNS.ClientClasses.IClient
{
    
    public interface IClientInitialize
    {
        SocketAndEndPoint Initialize(IPAddress address, int port);
    }
}
