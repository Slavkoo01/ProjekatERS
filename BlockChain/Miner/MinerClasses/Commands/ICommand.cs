using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.Commands
{
    internal interface ICommand
    {
        void Execute(Miner miner);
    }
}

