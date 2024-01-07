using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses.Commands
{
    internal class ClearCommand : ICommand
    {
        public void Execute(Client client)
        {
            ConsoleMessagesHandler.ClearCommandClient();
        }
    }
}
