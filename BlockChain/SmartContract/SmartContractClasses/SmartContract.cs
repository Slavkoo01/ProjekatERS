using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses
{
    public class SmartContract : IStartAsync, IInitialize, IRefresh
    {
        private StartMessageProcessor processor = new StartMessageProcessor();
        private List<FinishedSocket> clients = new List<FinishedSocket>();
        private List<FinishedSocket> miners = new List<FinishedSocket>();
        internal static List<InfoClient> infoClients = new List<InfoClient>();
        public void Initialize()
        {
            //processor.ClearFile();
            processor.ClearMessageFile();       //usolidjeno
            clients.Add(new FinishedSocket(25000, "socket_0"));
            clients.Add(new FinishedSocket(25001, "socket_1"));
            clients.Add(new FinishedSocket(25002, "socket_2"));
            clients.Add(new FinishedSocket(25003, "socket_3"));
            miners.Add(new FinishedSocket(25006, "socket_miner_6"));
            miners.Add(new FinishedSocket(25007, "socket_miner_7"));
            miners.Add(new FinishedSocket(25008, "socket_miner_8"));
            miners.Add(new FinishedSocket(25009, "socket_miner_9"));
        }

        public async Task StartAsync()
        {
            foreach (var client in clients)
                MessageLoopClient.StartMessageLoopClient(client);

            foreach (var miner in miners)
                MessageLoopMiner.StartMessageLoopMiner(miner);

            while (true)
            {
                await Task.Delay(1000);
                Refresh("refresh");
            }
        }

        public void Refresh(string userInput)
        {
            if (userInput.Equals("refresh"))
            {
                //infoClients = processor.ConnectedClientsList();
                infoClients = processor.ListOfConnectedClients();       //usolidjeno
                /* foreach (var client in infoClients) 
                 {
                     Console.WriteLine(client.ID + client.port);
                 }*/
            }

        }
    }
}

