using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MinerNS.MinerClasses.Commands
{
    public class ViewBlockChainCommand : ICommandM
    {
        public void Execute(Miner miner)
        {
            ConsoleMessageHandler.ViewBlockChain(miner.bc.ToString());
        }
    }
}
