using ClientNS.ClientClasses.IClient;
using ClientNS.ClientClasses.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses.Utilities;

namespace ClientNS.ClientClasses
{
    public class ClientStartMessageLoop 
    {
        public static void StartMessageLoop(Socket s, EndPoint ep)
        {
            
            if (s == null)
            {
                ConsoleMessagesHandler.StartMessageLoopClientNotInitialized();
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
                    
                    s.Poll(100000, SelectMode.SelectRead);
                    res = await ClientSendRecvHandler.RecvFrom(s, buffer_recv_segement, ep);
                    string message = Encoding.UTF8.GetString(buffer_recv, 0, res.ReceivedBytes);                   
                    MessageProcessor.ProcessMessage(message);
                }
            });

            }
            catch (Exception) { }
        }
    }
}
