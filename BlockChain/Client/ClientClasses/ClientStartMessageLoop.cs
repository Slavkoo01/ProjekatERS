using ClientNS.ClientClasses.IClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class ClientStartMessageLoop 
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

        _ = Task.Run(async () =>
            {
                SocketReceiveMessageFromResult res;
                while (true)
                {
                    //SocketInfoPrinter.PrintSocketInfo(s);
                   // Console.WriteLine("aaaa");
                    s.Poll(100000, SelectMode.SelectRead);
                    res = await ClientSendRecvHandler.RecvFrom(s, buffer_recv_segement, ep);
                    string message = Encoding.UTF8.GetString(buffer_recv, 0, res.ReceivedBytes);
                    if(message.Equals("Successful Transaction"))
                    {
                        Client.novac = Client.novac - GlobalData.amount;
                    }else if(message.Contains("Dobili ste: "))
                    {
                        string[] podaci = message.Split(":");
                        Client.novac = Client.novac + Int32.Parse(podaci[1].Trim());
                    }

                    
                    
                    Console.WriteLine(message);

                }
            });

            }
            catch (Exception) { }
        }
    }
}
