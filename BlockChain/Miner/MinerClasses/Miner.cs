using MinerNS.MinerClasses.IMiner;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses
{
    public class Miner
    {
        BlockChain bc = new BlockChain();
        private Socket socket;
        private EndPoint ep;
        private static IMinerInitialize minerInitialize = new MinerInitialize();
        private static MinerStartMessageLoop minerStartMessageLoop = new MinerStartMessageLoop();
        private static IMinerSend minerSend = new MinerSend();
        
        public SocketAndEndPoint socketAndEndPoint;
        private int port { get; set; }
        private string ID { get; set; }

        public static int BitCoinAmount { get; set; } = 0;
        public Miner(string ID, int port)
        {
            this.port = port;
            this.ID = ID;
        }
        public void InitializeMiner()
        {
            IPAddress address = IPAddress.Loopback;


            socketAndEndPoint = minerInitialize.Initialize(address, port);
        }

        public void StartMessageLoop()
        {
            ep = socketAndEndPoint.ep;
            socket = socketAndEndPoint.sock;
            MinerStartMessageLoop.StartMessageLoop(socket, ep);
        }

        public async Task Send(byte[] data)
        {
            
            minerSend.Send(data, socket, ep);
        }

        public async Task InitialMessage()
        {
            string pocetni = "pocetniMiner|" + ID + "|" + port;
            await Send(Encoding.UTF8.GetBytes(pocetni));

        }

        public void Stanje()
        {
            Console.WriteLine("Imate " + BitCoinAmount + " BitCoina");
        }
        public void Command(string userInput)
        {
            if (userInput.Equals("stanje"))
            {
                Stanje();
            }else if (userInput.Equals("chain"))
            {
                Console.WriteLine(bc.ToString());
                
            }
        }
    }
}