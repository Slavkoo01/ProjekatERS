using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    internal class InfoClient : IInfoClient
    {
        public string ID { get; set; }
        public int novac { get; set; }

        public int port { get; set; }

        public InfoClient(string ID, string novac, string port)
        {
            this.ID = ID;
            this.novac = int.Parse(novac);
            this.port = int.Parse(port);
        }
        public override string ToString()
        {
            string s = "pocetni" + "|" + ID + "|" + novac + "|" + port;
            return s;
        }
    }
}
