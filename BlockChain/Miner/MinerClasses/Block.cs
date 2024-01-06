using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses
{
    internal class Block
    {
        private string previousHashID { get; set; }
        public string currentHashID { get; set; }
        public Block(string prev = "None", string curr = "None")
        {
            previousHashID = prev;
            currentHashID = curr;
        }
        public override string ToString()
        {
            return "PrevID: " + previousHashID + "\nCurrID: " + currentHashID;
        }
    }
}
