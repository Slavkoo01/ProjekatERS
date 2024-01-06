using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses
{
    internal class InfoMiner
    {
        public string ID { get; set; }
       
        public int port { get; set; }

        public InfoMiner(string ID, string port)
        {
            this.ID = ID;
            this.port = int.Parse(port);
        }
        public override string ToString()
        {
            string s = "pocetniMiner" + "|" + ID + "|" + port;
            return s;
        }
    }
}
