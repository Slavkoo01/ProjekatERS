using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses.Commands
{
    public class BalanceCommand : ICommand
    {
        public void Execute(Client client)
        {
            ConsoleMessagesHandler.YourBalance();
        }
    }
}
