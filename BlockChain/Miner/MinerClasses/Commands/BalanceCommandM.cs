using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MinerNS.MinerClasses.Commands
{
    public class BalanceCommandM : ICommandM
    {
        public void Execute(Miner miner)
        {
            Console.WriteLine("Imate " + Miner.BitCoinAmount + " BitCoina");
        }
    }
}
