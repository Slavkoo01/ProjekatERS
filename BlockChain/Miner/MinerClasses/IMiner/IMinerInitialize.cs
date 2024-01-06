using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.IMiner
{
    public interface IMinerInitialize
    {
        SocketAndEndPoint Initialize(IPAddress address, int port);
    }
}
