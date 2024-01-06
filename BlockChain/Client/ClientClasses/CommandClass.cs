using ClientNS.ClientClasses.IClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class CommandClass : ICommandClass
    {
        public void Command(string userInput, TransactionClass t, Client client, StateClass s)
        {

            if (userInput.Equals("transakcija"))
            {
                string amount, target;
                Console.WriteLine("Unesite kolicinu novca koju dajete: ");
                amount = Console.ReadLine();

                Console.WriteLine("Unesite ID kome saljete novac: ");
                target = Console.ReadLine();
                t.Transaction(amount, target, client);
            }
            else if (userInput.Equals("stanje"))
            {
                s.State(client);
            }
            else
            {
                Console.WriteLine("Niste uneli dobru komandu, probajte ponovo.");
            }
        }
    }
}
