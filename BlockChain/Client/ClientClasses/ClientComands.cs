using ClientNS.ClientClasses.IClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    internal class ClientComands
    {
        private Client client;

        public ClientComands( Client client ) 
        {
            this.client = client;
        }
        private static readonly ICommandClass commandClass = new CommandClass();
        private static readonly TransactionClass transactionClass = new TransactionClass();
        private static readonly IState state = new StateClass();

        public void CommandOfTheClient(string userInput)
        {
            commandClass.Command(userInput, transactionClass, client, (StateClass)state);
        }

    }
}
