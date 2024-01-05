using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses
{
    internal class MessageLoopClient
    {
          
        public static void StartMessageLoopClient(FinishedSocket fs)
        {
            InfoClient ic = null;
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
                        Console.WriteLine("Before SendToAsync");
                        //NE RADI SEND
                       // await SendRecvHandler.SendTo(fs.socket, res.RemoteEndPoint, Encoding.UTF8.GetBytes("Succdcccccccccccccessful Transaction"));

                        Console.WriteLine("After SendToAsync");
                        if (fs.ep is System.Net.IPEndPoint ipEndPoint)
                        {
                            if (ipEndPoint.Port == 25000 || ipEndPoint.Port <= 25005)
                            {
                                
                                StandardMessage.MessageReceivedAsynchronously(buffer_recv, res.ReceivedBytes, fs, res.RemoteEndPoint);  //usolidjeno                            

                                //StandardMessage.MessagesRecevedAsync(buffer_recv, res.ReceivedBytes, fs, res.RemoteEndPoint);                              
                                //Console.WriteLine(ipEndPoint.Port + "<----PORT");
                            }

                        }



                       
                    }
                });

            }
            catch (SocketException ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }
    }
}
