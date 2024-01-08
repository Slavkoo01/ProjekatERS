using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses.Utilities
{
    public class MainRequests
    {
        public static int EnterStartingSumOfMoney()
        {
            int novac;
            Console.WriteLine("Izaberite količinu novca s kojom biste željeli početi");

            while (!int.TryParse(Console.ReadLine(), out novac) || novac <= 0)
            {
                Console.WriteLine("Unesite ispravan broj. Molimo vas da unesete samo pozitivne cijele brojeve.");
            }

            Console.WriteLine($"Odabrali ste {novac} kao početni iznos novca.");
            return novac;
        }

        public static string EnterClientID()
        {
            Console.WriteLine("Unesite ime klijenta:");
            return Console.ReadLine()!;
        }
    }
}
