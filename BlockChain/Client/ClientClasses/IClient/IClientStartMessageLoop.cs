using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Net;


namespace ClientNS.ClientClasses.IClient
{
    public interface IClientStartMessageLoop
    {
        //void StartMessageLoop(Socket s);
        // Socket StartMessageLoop(Socket s);
        Socket StartMessageLoop(Socket s, EndPoint ep);


    }
}
