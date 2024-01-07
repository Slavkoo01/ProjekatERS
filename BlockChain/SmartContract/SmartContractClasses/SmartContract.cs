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
using SmartContractNS.SmartContractClasses.Commands;
using SmartContractNS.SmartContractClasses.Interfaces;
using SmartContractNS.SmartContractClasses.MinerReletedClasses;
using SmartContractNS.Utilities;
using SmartContractNS.SmartContractClasses.Commands;
namespace SmartContractNS.SmartContractClasses
{
    public class SmartContract : IStartAsync, IInitialize
    {

        private readonly Dictionary<string, ICommandHandler> commandHandlers;
        private List<FinishedSocket> clients = new List<FinishedSocket>();
        private List<FinishedSocket> miners = new List<FinishedSocket>();

        public SmartContract()
        {
            commandHandlers = new Dictionary<string, ICommandHandler>
            {
                { "ledger", new LedgerCommandHandler() },
                { "clients", new ClientsCommandHandler() },
                { "miners", new MinersCommandHandler() },
                { "clear", new ClearCommandHandler() }
            };
        }
        

        
        internal static List<InfoClient> recepients = new List<InfoClient>();
        internal static List<InfoMiner> workingMiners = new List<InfoMiner>();
        public void Initialize()
        {

            clients.Add(new FinishedSocket(25000, "socket_0"));
            clients.Add(new FinishedSocket(25001, "socket_1"));
            clients.Add(new FinishedSocket(25002, "socket_2"));
            clients.Add(new FinishedSocket(25003, "socket_3"));
            miners.Add(new FinishedSocket(25006, "socket_miner_6"));
            miners.Add(new FinishedSocket(25007, "socket_miner_7"));
            miners.Add(new FinishedSocket(25008, "socket_miner_8"));
            miners.Add(new FinishedSocket(25009, "socket_miner_9"));
            if (clients.Count < 1 || miners.Count < 1)
            {
                Console.WriteLine("Neuspesno dodavanje odredjenog broja cliejenata ili minera");
            }
        }

        public async Task StartAsync()
        {
            if(clients.Count == 0 || miners.Count == 0) {
                Console.WriteLine("Nema minera ili klijenata");
            }
            foreach (var client in clients)
                MessageLoopClient.StartMessageLoopClient(client);

            foreach (var miner in miners)
                MessageLoopMiner.StartMessageLoopMiner(miner);
 
        }


        public void Commands(string userInput)
        {
            if (commandHandlers.TryGetValue(userInput, out var commandHandler))
            {
                commandHandler.Handle();
            }
            else
            {
                Console.WriteLine($"No handler found for command: {userInput}");
            }
        }
        public async Task MinerCompetition()
        {
            while (true)
            {
                await Task.Delay(1000);

                if (!Ledger.ledger.Equals("ledger>") && Ledger.ledger.Length > "ledger>".Length && workingMiners.Count != 0)
                {
                   
                    Random random = new Random();
                    int randomMiner = random.Next(0, workingMiners.Count);                   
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

