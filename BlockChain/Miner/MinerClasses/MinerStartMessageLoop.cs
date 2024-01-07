using MinerNS.MinerClasses.IMiner;
using MinerNS.MinerClasses.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MinerNS.MinerClasses
{
    public class MinerStartMessageLoop
    {
        public static void StartMessageLoop(Socket s, EndPoint ep)
        {

            if (s == null)
            {
                Console.WriteLine("StartMessageLoop: Client is not initialized. Call Initialize method first.");
                return;
            }
            try
            {
                byte[]? buffer_recv = new byte[4096];
                ArraySegment<byte> buffer_recv_segement = new ArraySegment<byte>(buffer_recv);
                var messageProcessor = new ServerMessageProcessor(s);
                _ = Task.Run(async () =>
                {
                    SocketReceiveMessageFromResult res;
                    while (true)
                    { 
                        await messageProcessor.ProcessMessagesAsync(buffer_recv, buffer_recv_segement, ep);
                    }
                });

            }
            catch (Exception) { }
        }
    }
}
