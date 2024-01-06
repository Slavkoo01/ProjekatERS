using ClientNS.ClientClasses.IClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class StateClass : IState
    {
        public void State(Client client)
        {

            Console.WriteLine("Stanje na vasem racunu iznosi: " + Client.novac);


        }
    }
}
