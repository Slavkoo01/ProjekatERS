using MinerNS.MinerClasses.IMiner;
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
        /* private byte[] buffer_recv;
         private ArraySegment<byte> buffer_recv_segement;
         public void StartMessageLoop(Socket s, EndPoint ep)
         {
             if (s == null)
             {
                 Console.WriteLine("StartMessageLoop: Client is not initialized. Call Initialize method first.");
                 return;
             }
             _ = Task.Run(async () =>
             {
                 SocketReceiveMessageFromResult res;
                 while (true)
                 {
                     Console.WriteLine("aaaa"); // Check if this is printed
                     s.Poll(100000, SelectMode.SelectRead);
                     res = await MinerSendRecvHandler.RecvFrom(s, buffer_recv_segement, ep);
                     string message = Encoding.UTF8.GetString(buffer_recv, 0, res.ReceivedBytes);
                     Console.WriteLine(message);
                 }
             });
             return ;
         }
     }*/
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

                _ = Task.Run(async () =>
                {
                    SocketReceiveMessageFromResult res;
                    while (true)
                    {
                        //SocketInfoPrinter.PrintSocketInfo(s);
                        // Console.WriteLine("aaaa");
                        s.Poll(100000, SelectMode.SelectRead);
                        res = await MinerSendRecvHandler.RecvFrom(s, buffer_recv_segement, ep);
                        string message = Encoding.UTF8.GetString(buffer_recv, 0, res.ReceivedBytes);
                        Console.WriteLine(message);


                        

                    }
                });

            }
            catch (Exception) { }
        }
    }
}
