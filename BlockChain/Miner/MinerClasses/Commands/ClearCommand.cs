using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.Commands
{
    internal class ClearCommand : ICommand
    {
        public void Execute(Miner miner)
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\t\t\t<<<<MINER>>>>");
        }
    }
}
