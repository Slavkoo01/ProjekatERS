using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Blockchain
{
    public class Smart_Contract
    {
        private List<Client> clients = new List<Client>();
        private List<Miner> miners = new List<Miner>(); 
        public void AddClient(Client client)
        {
            clients.Add(client);
        }
        public void RemoveClient(Client client) { 
            clients.Remove(client);
        }
        public void AddMiner(Miner miner)
        {
            miners.Add(miner);
        }
        public void RemoveMiner(Miner miner)
        {
            miners.Remove(miner);
        }
        public void ClearMiners()
        {
            miners.Clear();
        }
        public void ClearClients()
        {
            clients.Clear();
        }
    }
}
