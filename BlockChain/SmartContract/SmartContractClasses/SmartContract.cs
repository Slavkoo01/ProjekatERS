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
                foreach(var miner in infoMiners)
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
                
                if (!string.IsNullOrEmpty(Ledger.ledger) && infoMiners.Count != 0)
                {
                    Console.WriteLine("KEK");
                    Random random = new Random();
                    int randomMiner = random.Next(0, infoMiners.Count);
                   // Console.WriteLine("AAAA" + minersRes[0].RemoteEndPoint);
                      
                    foreach (var miner in miners)
                    {
                        if (miner.port == infoMiners[randomMiner].port)
                        {
                            foreach(var recv in minersRes)
                            {
                                if(recv.port == infoMiners[randomMiner].port)
                                {
                                    await SendRecvHandler.SendTo(miner.socket, recv.res.RemoteEndPoint, Encoding.UTF8.GetBytes(Ledger.ledger));
                                    Console.WriteLine($"ledger sent to the {miner.socketName} at port: {miner.port}");
                                }
                            }
                            
                            Ledger.ledger = "";
                            
                        }
                    }
                }

            }

        }
    }
}

