using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses
{
    internal class MatematickiZadatakClass
    {
        public static string MatematickiZadatak(string hash)
        {
            string trazeniHasKod = hash; // Initialize with the provided hash
            string tajnaUniverzuma = "";
            string podaci_string = "";
            string x = "";
            int prayersUp = -1;
            Random rand = new Random();
            int i = 0;

            while (true)
            {
                if (trazeniHasKod.Length >= 3 && trazeniHasKod[0].Equals('0') && trazeniHasKod[1].Equals('0') && trazeniHasKod[2].Equals('0'))
                {
                    break;
                }

                prayersUp = rand.Next(1, 999999999);
                x = prayersUp.ToString();
                tajnaUniverzuma = podaci_string + x;
                trazeniHasKod = Hashing_Function.ComputeSha256Hash(tajnaUniverzuma);
               // Console.WriteLine($"Pokusaj {i}: " + trazeniHasKod);
                i++;
            }
            
            return trazeniHasKod;
        }
    }
}
