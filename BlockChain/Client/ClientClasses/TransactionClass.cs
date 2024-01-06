using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class TransactionClass
    {
        public async void Transaction(string amount, string target, Client client)
        {

            GlobalData.amount = Int32.Parse(amount);


            DateTime dateTime = DateTime.Now;
            string transaction = "trans" + "|" + client.ID + "|" + client.port + "|" + amount + "|" + target + "|" + dateTime;
            await client.Send(Encoding.UTF8.GetBytes(transaction));
        }
    }
}
