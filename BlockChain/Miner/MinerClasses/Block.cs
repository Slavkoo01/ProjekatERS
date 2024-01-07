using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MinerNS.MinerClasses.IMiner;

namespace MinerNS.MinerClasses
{
    internal class Block : IBlock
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
