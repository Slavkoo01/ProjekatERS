using ClientNS.ClientClasses.IClient;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class ClientComands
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
            bool flag = false;
            for(int i = 0; i < userInput.Length; i++){
                if (userInput[i].Equals("1")  || userInput[i].Equals("2")  || userInput[i].Equals("3")  || userInput[i].Equals("4")
                    || userInput[i].Equals("5")  || userInput[i].Equals("6") || userInput[i].Equals("7") || userInput[i].Equals("8")
                    || userInput[i].Equals("9")  || userInput[i].Equals("0"))
                {
                    flag = true;
                    break;
                }
            }
            if(flag == true)
            {
                Console.WriteLine("Ne sme se nalaziti ni jedan broj u komandi, probajte ponovo bez brojeva.");
            }
            commandClass.Command(userInput, transactionClass, client, (StateClass)state);
        }

    }
}
