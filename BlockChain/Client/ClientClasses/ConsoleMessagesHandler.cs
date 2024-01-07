using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class ConsoleMessagesHandler
    {
        public static void YourBalance()
        {
            Console.WriteLine("Your account balance is: " + Client.novac);
        }
        public static void ClearCommandClient()
        {
            if (Console.IsOutputRedirected || Console.IsInputRedirected)
            {
                Console.WriteLine("Konzola je presumerena zbog unit testa");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("\t\t\t\t\t\t\t<<<<Client>>>>");
                Console.WriteLine($"Vas ID: {Client.ID}");
                Console.WriteLine($"Vas Port: {Client.port}");
                Console.WriteLine();

            }
        }

        public static void EnterAmount()
        {
            Console.WriteLine("Unesite Novac koji dajete: ");
        }

        public static void NijeDobarZapis()
        {
            Console.WriteLine("Nije dobra zapis, probajete ponovo! ");
        }
        public static void EnterID()
        {
            Console.WriteLine("Unesite ID kome saljete: ");
        }
        public static void SuccessfullTransactionOrYouRecieved(string message)
        {
            Console.WriteLine(message);
        }

        public static void WithoutNumber()
        {
            Console.WriteLine("Ne sme se nalaziti ni jedan broj u komandi, probajte ponovo bez brojeva.");
        }

        public static void StartMessageLoopClientNotInitialized()
        {
            Console.WriteLine("StartMessageLoop: Client is not initialized. Call Initialize method first.");
        }

        public static void ListOfCommandsAvaliable()
        {
            Console.WriteLine("Dostupne Komande:");
            Console.WriteLine("   transakcija");
            Console.WriteLine("   stanje");
            Console.WriteLine("   clear");
        }
    }
}
