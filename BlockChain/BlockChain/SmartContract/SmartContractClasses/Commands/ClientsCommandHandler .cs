using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.Commands
{
    public class ClientsCommandHandler : ICommandHandler
    {
        public void Handle()
        {
            foreach (var client in SmartContract.recepients)
            {
                ConsoleMessageHandler.ViewClientList(client);
            }
        }
    }
}
