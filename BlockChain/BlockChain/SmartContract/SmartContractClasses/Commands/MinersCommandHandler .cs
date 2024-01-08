using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.Commands
{
    public class MinersCommandHandler : ICommandHandler
    {
        public void Handle()
        {
            foreach (var miner in SmartContract.workingMiners)
            {
                ConsoleMessageHandler.ViewMinerList(miner);
            }
        }
    }
}
