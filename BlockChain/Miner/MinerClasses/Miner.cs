using MinerNS.MinerClasses.Commands;
using MinerNS.MinerClasses.IMiner;
using MinerNS.MinerClasses.Utilities;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses
{
    public class Miner
    {
        internal BlockChain bc { get; set; } = new BlockChain();
        internal static Socket? socket { get; set; }
        private EndPoint? ep;
        private Dictionary<string, ICommandM> commands;

        public static int port { get; set; }
        public static string? ID { get; set; }

        public static int BitCoinAmount { get; set; } = 0;
        public Miner(string IDs, int ports)
        {
            port = ports;
            ID = IDs;
            commands = new Dictionary<string, ICommandM>
            {
                { "stanje", new BalanceCommandM() },
                { "chain", new ViewBlockChainCommand() },
                { "clear", new ClearCommandM() }
            };
        }
        public Miner() { }
        public void InitializeMiner()
        {
            if(port > 70000)
            {
                Console.WriteLine("Preveliki port za minera, ne sme da bude preko 70000");
            }
            else
            {
                ep = new IPEndPoint(IPAddress.Loopback, port);

            
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram,
                ProtocolType.Udp);

                socket.SetSocketOption(SocketOptionLevel.IP,
                    SocketOptionName.PacketInformation, true);            

            }
        }

        public void StartMessageLoop()
        {          
            if(socket == null || ep == null)
            {
                Console.WriteLine("Socket ili end point su null");
            }
            else
            {
            MinerStartMessageLoop.StartMessageLoop(socket, ep);

            }
        }


        public async Task InitialMessage()
        {
            if (ID == "" || port > 70000)
            {
                Console.WriteLine("Nemamo ID za pocetnog minera, ili port nije u dobrom opsegu");
            }
            else
            {
                string pocetni = "pocetniMiner|" + ID + "|" + port;
                if (socket != null && ep != null)
                {
                await MinerSendRecvHandler.Send(Encoding.UTF8.GetBytes(pocetni),socket,ep);

                }
            }

        }
        public void Command(string userInput)
        {
            if (commands.TryGetValue(userInput, out var command))
            {
                command.Execute(this);
            }
            else
            {
                Console.WriteLine("Invalid command. Please try again.");
            }
        }
    }
}