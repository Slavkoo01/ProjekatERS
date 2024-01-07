using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses.Utilities
{
    internal class MatematickiZadatakClass
    {
        public static string MatematickiZadatak(string hash)
        {
            string trazeniHasKod = hash; // Initialize with the provided hash
            string tajnaUniverzuma;

            string x;

            Random rand = new Random();
            int i = 0;
            Console.ForegroundColor = ConsoleColor.Blue;
            
            while (true)
            {
                if (trazeniHasKod.Length >= 3 && trazeniHasKod[0].Equals('0') && trazeniHasKod[1].Equals('0') && trazeniHasKod[2].Equals('0'))
                {
                    break;
                }

                x = rand.Next(1, 999999999).ToString();
                trazeniHasKod += trazeniHasKod + x;
                trazeniHasKod = Hashing_Function.ComputeSha256Hash(trazeniHasKod);

               // Console.WriteLine($"    Pokusaj {i}: " + trazeniHasKod);
                i++;
            }
            Console.ResetColor();

            return trazeniHasKod;
        }
    }
}
