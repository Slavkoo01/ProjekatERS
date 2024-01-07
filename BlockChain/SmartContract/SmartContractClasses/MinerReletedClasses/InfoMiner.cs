using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.MinerReletedClasses
{
    internal class InfoMiner
    {
        public string ID { get; set; }

        public int port { get; set; }

        public EndPoint ep { get; set; }

        public string socketName { get; set; } = "";
        public Socket s { get; set; }
        
        public InfoMiner(string ID, string port, EndPoint ep = null, Socket s = null)
        {
            this.s = s;
            this.ep = ep;
            this.ID = ID;
            this.port = int.Parse(port);
        }
        public override string ToString()
        {
            string result = $"Miner Information :\n" +
                            $"  ID: {ID}\n" +
                            $"  Port: {port}\n" +
                            $"  EndPoint: {ep}\n" +
                            $"  SocketName: {socketName}\n";

            return result;
        }
    }
}
