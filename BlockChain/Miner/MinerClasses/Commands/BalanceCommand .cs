using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MinerNS.MinerClasses.Commands
{
    internal class BalanceCommand : ICommand
    {
        public void Execute(Miner miner)
        {
            Console.WriteLine("Imate " + Miner.BitCoinAmount + " BitCoina");
        }
    }
}
