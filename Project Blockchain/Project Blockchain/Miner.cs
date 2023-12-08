using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Blockchain
{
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

    }
}
