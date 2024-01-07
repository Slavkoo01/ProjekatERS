using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.Commands
{
    public class ClearCommandHandler : ICommandHandler
    {
        public void Handle()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\t\t\t<<<<SERVER>>>>");
        }
    }
}
