using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Blockchain
{
    public class Client
    {
        private string id_klijenta;
        private string vrednost;
        private DateTime datum_vreme;

        public Client()
        {
            this.Id_klijenta = "-1";
            this.vrednost = "nema vrednost";
            this.datum_vreme = DateTime.Now;
        }

        public Client(string id_klijenta, string vrednost, DateTime datum_vreme)
        {
            this.Id_klijenta = id_klijenta;
            this.Vrednost = vrednost;
            this.Datum_vreme = datum_vreme;
        }
        public string Id_klijenta { get => id_klijenta; set => id_klijenta = value; }
        public string Vrednost { get => vrednost; set => vrednost = value; }
        public DateTime Datum_vreme { get => datum_vreme; set => datum_vreme = value; }
        public override string ToString()
        {
            return "Id klijenta je: " + Id_klijenta + ", vrednost je: " + vrednost + ", datum i vreme su: " + datum_vreme;
        }
    }
}
