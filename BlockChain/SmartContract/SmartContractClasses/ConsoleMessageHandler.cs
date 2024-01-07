using SmartContractNS.SmartContractClasses.ClientReletedClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.MinerReletedClasses;
namespace SmartContractNS.SmartContractClasses
{
    public class ConsoleMessageHandler
    {
        public static void TransactionMessae(string message)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("TRANSACTION MESSAGE CLIENT: ");
            Console.ResetColor();
            Console.WriteLine($" \"{message}\".");
            
        }
        public static void EmptyList( )
        {
            Console.WriteLine($"Empty List");
        }
        public static void InitialMessageClient(string message) {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("POCETNI MESSAGE CLIENT:");
            Console.ResetColor();
            Console.WriteLine($" \"{message}\".");
        }
        public static void InitialMessageMiner(string message)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("POCETNI MESSAGE MINER: ");
            Console.ResetColor();
            Console.WriteLine(message);
        }
        public static void HashPreview(string hash)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("HASH: ");
            Console.ResetColor();
            Console.WriteLine(hash);
        }
        public static void ClearCommand()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\t\t\t\t\t\t\t<<<<SERVER>>>>");
            Console.ResetColor();
        }

        public static void ViewClientList(InfoClient client) 
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(client);          
            Console.ResetColor();
        }
        public static void ViewLedger(string ledger)
        {
            Console.WriteLine(ledger);
        }
        public static void ViewMinerList(InfoMiner miner)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(miner);
            Console.ResetColor();
        }
        public static void LedgerSentTo(string socketName, int port)
        {
            Console.WriteLine($"ledger has been sent at port: {port}");
        }

        public static void CheckSocketError(string socketName)
        {
            Console.WriteLine($"{socketName} is not initialized");
        }
        public static void ListOfAvailableCommands()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Dostupne Komande:");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   ledger ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" (Prikaz trenutnog ledgera)");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   clients ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("(Prikaz svih prijavljenih klijenata)");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   miners ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" (Prikaz svih prijavljenih minera)");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   clear ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("  (Očisti Terminal)");

            Console.ResetColor();
        }
        public static async void ServerIsListening()
        {
            Console.WriteLine($"Server Listening...");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\t\t\t\t\t\t\t<<<<SERVER>>>>");
            Console.ResetColor();


        }
    }
}
