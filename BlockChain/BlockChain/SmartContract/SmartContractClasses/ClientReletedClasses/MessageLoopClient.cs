using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;
using SmartContractNS.Utilities;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    public class MessageLoopClient
    {

        public static void StartMessageLoopClient(FinishedSocket fs)
        {
        
            ErrorHandling.CheckSocketInitialization(fs.socket, fs.socketName);
            try
            {
                if(fs.socket == null || fs.socketName == null) {
                    Console.WriteLine("Nema socketa nad kojim moze da se primeni");
                }
                else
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
                            if (ipEndPoint.Port == 25000 || ipEndPoint.Port <= 25005)
                            {
                                
                               await StandardMessage.MessageReceivedAsynchronously(buffer_recv, res.ReceivedBytes, fs, res.RemoteEndPoint);  //usolidjeno                            

                                
                            }
                        }
                    }
                });
                }

            }
            catch (SocketException ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }
    }
}
