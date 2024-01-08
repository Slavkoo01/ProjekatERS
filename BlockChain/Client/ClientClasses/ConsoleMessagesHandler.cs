using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ClientNS.ClientClasses
{
    public class ConsoleMessagesHandler
    {
        public static void YourBalance()
        {
            Console.Write("Your account balance is: " + Client.novac);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" BitCoina");
            Console.ResetColor();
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
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\t\t\t\t\t\t\t<<<<CLIENT>>>>");
                Console.ResetColor();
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
            if (message.Equals("Successful Transaction"))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(message);
                Console.ResetColor();
            }
            else if (message.Equals("Failed Transaction"))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(message);
                Console.ResetColor();
            }
            else
            {
                Console.Write(message);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" Bitcoina");
                Console.ResetColor();
            }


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
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Dostupne Komande:");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   transakcija ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("(Transakcija između prijavljenih klijenata)");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   stanje ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("     (Trenutno stanje na računu)");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   clear ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("      (Očisti Terminal)");

            Console.ResetColor();
        }
    }
}
