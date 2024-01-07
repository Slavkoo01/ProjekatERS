using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses.Commands
{
    public class TransactionCommand : ICommand
    {
        private readonly TransactionClass? transaction;

        public TransactionCommand() { }

        public TransactionCommand(TransactionClass transaction)
        {
            this.transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
        }

        public void Execute(Client client)
        {
            if (client == null)
            {
                Console.WriteLine("Problem kod transakcije, klijent je null");
            }
            else
            {
                string amount, target;
                do
                {
                    ConsoleMessagesHandler.EnterAmount();
                    amount = Console.ReadLine()!;

                    if (!IsValidAmount(amount))
                    {
                        ConsoleMessagesHandler.NijeDobarZapis();
                    }

                } while (!IsValidAmount(amount));

                ConsoleMessagesHandler.EnterID();
                target = Console.ReadLine()!;
                if (target != null && amount != null)
                {
                    transaction?.Transaction(amount, target, client);
                }
                else
                {
                    Console.WriteLine("target and amount are null");
                }
            }
        }

        public bool IsValidAmount(string amount)
        {
            if (int.TryParse(amount, out int parsedAmount))
            {
                return parsedAmount >= 0;
            }

            return false;
        }
    }

}
