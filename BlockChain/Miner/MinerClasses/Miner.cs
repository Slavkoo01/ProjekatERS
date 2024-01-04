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
        private Socket socket;
        private EndPoint ep;
        private static IMinerInitialize minerInitialize = new MinerInitialize();
        private static IMinerStartMessageLoop minerStartMessageLoop = new MinerStartMessageLoop();
        private static IMinerSend minerSend = new MinerSend();
        private Socket temp_sock;
        public SocketAndEndPoint socketAndEndPoint;
        private int port { get; set; }
         
        public Miner (int port) 
        {
            this.port = port;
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
            temp_sock = minerStartMessageLoop.StartMessageLoop(socket, ep);
        }

        public async Task Send(byte[] data)
        {
            ep = socketAndEndPoint.ep;
            minerSend.Send(data, temp_sock, ep);
        }
    }
}