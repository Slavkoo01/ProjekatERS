using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses
{
    internal class InfoClient : IInfoClient
    {
        public string ID { get; set; }
        public int novac { get; set; }

        public int port { get; set; }

        public InfoClient(string ID, string novac, string port)
        {
            this.ID = ID;
            this.novac = Int32.Parse(novac);
            this.port = Int32.Parse(port);
        }
    }
}
