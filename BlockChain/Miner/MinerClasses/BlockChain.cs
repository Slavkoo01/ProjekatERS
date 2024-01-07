using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MinerNS.MinerClasses.IMiner;

namespace MinerNS.MinerClasses
{
    internal class BlockChain : IBlockChain
    {
        public static List<Block> blockChain = new List<Block>();

        public override string ToString()
        {
            if (blockChain.Count == 0)
            {
                return "NoBlocksInBlockChain";
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < blockChain.Count; i++)
            {
                sb.AppendLine($"Block {i}: {blockChain[i]}");
            }

            return sb.ToString();
        }
    }
}
