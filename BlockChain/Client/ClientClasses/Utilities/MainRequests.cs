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
            Console.WriteLine("Izaberite kolicinu novca s kojom bi da pocnete");
            while (!int.TryParse(Console.ReadLine(), out novac))
            {
                Console.WriteLine("Unesite ispravan broj. Molimo vas da unesete samo cijele brojeve.");
            }
            Console.WriteLine($"Odabrali ste {novac} kao pocetni iznos novca.");
            return novac;
        }

        public static string EnterClientID()
        {
            Console.WriteLine("Unesite ime klijenta:");
            return Console.ReadLine();
        }
    }
}
