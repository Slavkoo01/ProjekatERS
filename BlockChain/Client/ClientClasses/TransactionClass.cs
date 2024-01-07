using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses.Utilities;

namespace ClientNS.ClientClasses
{
    public class TransactionClass
    {
        public TransactionClass(){}
        public async void Transaction(string amount, string target, Client client)
        {
            GlobalData.amount = Int32.Parse(amount);
            DateTime dateTime = DateTime.Now;
            string transaction = "trans" + "|" + Client.ID + "|" + Client.port + "|" + amount + "|" + target + "|" + dateTime;
            await client.Send(Encoding.UTF8.GetBytes(transaction));
        }
    }
}
