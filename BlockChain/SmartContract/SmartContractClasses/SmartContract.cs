using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.ClientReletedClasses;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses
{
    public class SmartContract : IStartAsync, IInitialize
    {
        private StartMessageProcessor processorClient = new StartMessageProcessor();
        private MinerMessageProcessor processorMiner = new MinerMessageProcessor();

        private List<FinishedSocket> clients = new List<FinishedSocket>();
        private List<FinishedSocket> miners = new List<FinishedSocket>();
        internal static List<InfoClient> infoClients = new List<InfoClient>();
        internal static List<InfoMiner> infoMiners = new List<InfoMiner>();

        internal static List<MinerEndPointcs> minersRes = new List<MinerEndPointcs>();
        internal static List<InfoClient> recepients = new List<InfoClient>();
        internal static List<InfoMiner> workingMiners = new List<InfoMiner>();
        public void Initialize()
        {
            //processor.ClearFile();
            processorClient.ClearMessageFile();       //usolidjeno
            processorMiner.ClearMessageFile();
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
                
                await Task.Delay(2000);
                //will refresh infoClient
                infoClients = processorClient.ListOfConnectedClients();
                infoMiners = processorMiner.ConnectedClientsList();
                


            }
        }

        public void Refresh()
        {               
                infoClients = processorClient.ListOfConnectedClients();
                infoMiners = processorMiner.ConnectedClientsList();     //usolidjeno            
       
        }
        public void Commands(string userInput)
        {
            if (userInput.Equals("ledger"))
            {
                Console.WriteLine(Ledger.ledger);
            }
            else if (userInput.Equals("clients"))
            {
                foreach(var client in infoClients)
                {
                    Console.WriteLine(client);
                }
            }else if (userInput.Equals("miners"))
            {
                foreach(var miner in workingMiners)
                {
                    Console.WriteLine(miner);
                }
            }else if (userInput.Equals("refresh"))
            {
                Refresh();
            }

        }
        public async Task MinerCompetition()
        {
            while (true)
            {
                await Task.Delay(1000);

                if (!Ledger.ledger.Equals("ledger>") && Ledger.ledger.Length > "ledger>".Length && workingMiners.Count != 0)
                {
                   // Console.WriteLine("KEK");
                    Random random = new Random();
                    int randomMiner = random.Next(0, infoMiners.Count);
                    // Console.WriteLine("AAAA" + minersRes[0].RemoteEndPoint);
                    Socket s = workingMiners[randomMiner].s;
                    EndPoint ep = workingMiners[randomMiner].ep;
                    string socketName = workingMiners[randomMiner].socketName;
                    int port = workingMiners[randomMiner].port;
                    
                    await SendRecvHandler.SendTo(s, ep, Encoding.UTF8.GetBytes(Ledger.ledger));
                    Console.WriteLine($"ledger sent to the {socketName} at port: {port}");
                        
                    
                    Ledger.ledger = "ledger>";
                }

            }
        }
    }
}

