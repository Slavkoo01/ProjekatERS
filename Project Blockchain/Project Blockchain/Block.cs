using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Blockchain
{
    public class Block
    {
        private string id;
        private string podaci;
        private string id_prethodnog;

        public Block()
        {
            this.id = "-1";
            this.podaci = "nema podataka";
            this.id_prethodnog = "-1";
        }

        public Block(string id, string podaci, string id_prethodnog)
        {
            this.id = Hashing_Function.ComputeSha256Hash(id);   //NESTO NECE
            this.podaci = podaci;
            this.id_prethodnog = id_prethodnog;
        }

        public string GetId() { return id; }
        public string GetPodaci() { return podaci; }
        public string GetId_prethodnog() {  return id_prethodnog; }
        public void SetId(string id) { this.id = id;}
        public void SetPodaci(string podaci) {  this.podaci = podaci;}
        public void SetId_prethodnog(string id_prethodnog) { this.id_prethodnog = id_prethodnog;}

        public string Id { get => id; set => id = value; }
        public string Podaci { get => podaci; set => podaci = value; }
        public string Id_prethodnog { get => id_prethodnog; set => id_prethodnog = value; }

       /* public static string ToString(Block block)
        {
            return "Id: "+ block.id + ", Podaci: "+ block.podaci + ", Id prehodnog: " + block.id_prethodnog; 
        }*/
        public override string ToString()
        {
            return "Id: " + id + ", Podaci: " + podaci + ", Id prehodnog: " + id_prethodnog;
        }
    }
}
