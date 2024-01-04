using System;
using System.Collections.Generic;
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
        public void Command (string userInput) 
        {
            
            if (userInput.Equals("transakcija")) 
            {
                string amount, target;
                Console.WriteLine("Unesite kolicinu novca koju dajete: ");
                amount = Console.ReadLine();

                Console.WriteLine("Unesite ID kome saljete novac: ");
                target = Console.ReadLine();
                Transaction(amount, target);
            }
            else if(userInput.Equals("stanje"))
            {
                State();
            }
        }

        public async void Transaction(string amount, string target) 
        {
            DateTime dateTime = DateTime.Now;
            string transaction = "trans" + "|" + client.ID + "|" + client.port + "|" + amount + "|" + target + "|" + dateTime;
            await client.Send(Encoding.UTF8.GetBytes(transaction));
        }
        public void State() 
        {
            Console.WriteLine("Stanje na vasem racunu iznosi: " + client.novac);
        }

    }
}
