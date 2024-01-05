using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses.IClient
{
    public interface ICommandClass
    {
        void Command(string userInput, TransactionClass t, Client client, StateClass s);
    }
}
