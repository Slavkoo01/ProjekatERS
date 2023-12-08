using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Blockchain
{
    public class BlockChain : IAddBlock
    {
        string id_prethodno_dodatog = "666";
        private List<Block> blocks = new List<Block>();

        private List<Client> clients = new List<Client>();

        public void AddClient(Client client)
        {
            clients.Add(client);
        }

        public void AddBlock(Block block)   //ova metoda MOJ superbowl
        {
            if(blocks.Count == 0)
            {
                block.Id_prethodnog = "prvi je, nema prethodnika";
                blocks.Add(block);
                id_prethodno_dodatog = block.Id;
            }
            else
            {
                block.Id_prethodnog = id_prethodno_dodatog;
                blocks.Add(block);
                id_prethodno_dodatog = block.Id;
            }

        }
        public List<Block> Blocks
        {
            get { return blocks; }
        }
        public List<Client> Clients
        { 
            get { return clients; } 
        }
        public override string ToString()
        {
            string retVal = "";
            Console.WriteLine("Blokovi: ");
            foreach (Block b in blocks)
            {
                retVal += b.ToString() + "\n";
            }
            retVal += "Klijenti: \n";
            foreach (Client c in clients)
            {
                retVal += c.ToString() + "\n";
            }
            return retVal;
        }

    }
}
