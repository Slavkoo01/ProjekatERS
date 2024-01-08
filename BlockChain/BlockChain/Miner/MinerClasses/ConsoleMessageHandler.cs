using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses
{
    public class ConsoleMessageHandler
    {
        public static void BitCoinBalance()
        {
            Console.Write("Imate " + Miner.BitCoinAmount);
            Console.ForegroundColor= ConsoleColor.Yellow;
            Console.WriteLine(" BitCoina");
            Console.ResetColor();
        }

        public static void ClearCommand()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t<<<<MINER>>>>");
            Console.ResetColor();
            Console.WriteLine("Miner ID: " + Miner.ID);
            Console.WriteLine("Miner Port: " + Miner.port);
        }
        public static void ViewBlockChain(string command) 
        {
            Console.WriteLine(command);
        }

        public static void RawHash(string rawHash)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("HASH: ");
            Console.ResetColor();
            Console.WriteLine(rawHash);
        }
        public static void SuccessfullBlockValidation( )
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("UspesnoValidiranBlok");
            Console.ResetColor();
        }
        public static void IndividualHashTry(int i, string trazeniHasKod)
        {
            Console.Write($"    Pokusaj {i}: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(trazeniHasKod);
            Console.ResetColor();
        }
        public static void StartMessageLoopClientIsNotInitialized()
        {
            Console.WriteLine("StartMessageLoop: Client is not initialized. Call Initialize method first.");
        }
        public static void ServerRecievedMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("Server sent: ");
            Console.ResetColor();
            Console.WriteLine(message);
        }
        public static void ListOfAvalableCommands()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Dostupne Komande:");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   stanje ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("(Trenutno stanje na računu)");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   chain ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" (Prikaz do sada napravljenih blokova)");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   clear ");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" (Očisti Terminal)");

            Console.ResetColor();
        }

    }
}
