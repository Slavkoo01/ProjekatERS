using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.Commands
{
    public class ClearCommandM : ICommandM
    {
        public void Execute(Miner miner)
        {
            if (Console.IsOutputRedirected || Console.IsInputRedirected)
            {
                Console.WriteLine("Konzola je presumerena zbog unit testa");
            }
            else
            {
                // Console is available
                Console.Clear();
                Console.WriteLine("\t\t\t\t\t\t\t<<<<MINER>>>>");
            }
        }
    }
}
