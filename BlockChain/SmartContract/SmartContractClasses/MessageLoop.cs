using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses
{
    internal class MessageLoop
    {
          
        public static void StartMessageLoop(FinishedSocket fs)
        {
            ErrorHandling.CheckSocketInitialization(fs.socket, fs.socketName);
            try
            {
                byte[]? buffer_recv = new byte[4096];
                ArraySegment<byte> buffer_recv_segement = new ArraySegment<byte>(buffer_recv);

                _ = Task.Run(async () =>
                {                   
                    while (true)
                    {
                        SocketReceiveMessageFromResult res = await SendRecvHandler.RecvFrom(fs.socket, buffer_recv_segement, fs.ep);
                        
                        if (fs.ep is System.Net.IPEndPoint ipEndPoint)
                        {
                            if (ipEndPoint.Port == 25000)
                                StandardMessage.ClientSent(buffer_recv, res.ReceivedBytes);
                            else
                                StandardMessage.MinerSent(buffer_recv, res.ReceivedBytes);
                        }
                    }
                });
            }
            catch (SocketException ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }
    }
}
