using ClientNS.ClientClasses.IClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses.Commands
{
    public class CommandClass : ICommandClass
    {
        private readonly Dictionary<string, ICommand> commands;

        public CommandClass(TransactionClass transaction)
        {
            commands = new Dictionary<string, ICommand>
        {
            { "transakcija", new TransactionCommand(transaction) },
            { "stanje", new BalanceCommand() },
            { "clear", new ClearCommand() }
            // Add new command classes here as needed
        };
        }

        public void Command(string userInput, Client client)
        {
            if (commands.TryGetValue(userInput, out var command))
            {
                command.Execute(client);
            }
            else
            {
                Console.WriteLine("Invalid command. Please try again.");
            }
        }
    }
}
