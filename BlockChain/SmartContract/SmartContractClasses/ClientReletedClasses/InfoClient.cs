using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    internal class InfoClient : IInfoClient
    {
        public string ID { get; set; }
        public int novac { get; set; }

        public EndPoint ep { get; set; }

        public Socket s { get; set; }
        public int port { get; set; }

        public InfoClient(string ID, string novac, string port,EndPoint ep = null, Socket s = null)
        {
            this.s = s;
            this.ID = ID;
            this.novac = int.Parse(novac);
            this.port = int.Parse(port);
            this.ep = ep;
        }
        public override string ToString()
        {
            string result = $"Client Information:\n" +
                            $"  ID: {ID}\n" +
                            $"  Novac: {novac}\n" +
                            $"  Port: {port}\n"+
                            $"  EndPoint: {ep}\n";

            return result;
        }
    }
}
