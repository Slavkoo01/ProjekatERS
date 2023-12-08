using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Blockchain
{
    public class Podaci
    {
        string id;
        string vrednost;
        DateTime datumVreme;

        public string Id { get => id; set => id = value; }
        public string Vrednost { get => vrednost; set => vrednost = value; }
        public DateTime DatumVreme { get => datumVreme; set => datumVreme = value; }
    }
    public class Miner
    {
        private string id_minera;
        private double stanje_racuna;

        public Miner() {
            this.Id_minera = "-1";
            this.stanje_racuna = -1;
        }

        public Miner(string id_minera, double stanje_racuna)
        {
            this.Id_minera = id_minera;
            this.Stanje_racuna = stanje_racuna;
        }

        public string Id_minera { get => id_minera; set => id_minera = value; }
        public double Stanje_racuna { get => stanje_racuna; set => stanje_racuna = value; }
        public override string ToString()
        {
            return "Id minera je: " + id_minera + ", stanje na racunu je:" + stanje_racuna + " bitcoina";
        }
        Podaci p;
        public int MatematickiZadatak(Podaci p) //moj coup de gra
        {
            string trazeniHasKod = "";
            string tajnaUniverzuma = "";
            string podaci_string = "";
            string x = "";
            int prayersUp = -1;
            Random rand = new Random();

            while (true)
            {
                if (trazeniHasKod[0].Equals("0") && trazeniHasKod[1].Equals("0") 
                    && trazeniHasKod[2].Equals("0"))
                {
                    break;
                }
                podaci_string = p.Id + p.Vrednost + p.DatumVreme;
                prayersUp = rand.Next(1, 999999999);
                x = prayersUp.ToString();
                tajnaUniverzuma = podaci_string + x;
                Hashing_Function.ComputeSha256Hash(tajnaUniverzuma);    //ovaj broj kada se metne
            }   //u sha funkciju on ce dati 3 nule na pocetku, sad bezi iz whilea
            
            return Int32.Parse(tajnaUniverzuma);
        }
    }
}
