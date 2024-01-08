using MinerNS.MinerClasses.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MinerNS.MinerClasses.ProcessMessageContents;
namespace MinerNS.MinerClasses
{
    public class ServerMessageProcessor
    {
        private readonly Socket socket;
        private readonly Dictionary<string, IMessageHandler> messageHandlers;
        public ServerMessageProcessor(Socket socket)
        {
            this.socket = socket;
            messageHandlers = new Dictionary<string, IMessageHandler>
        {
            { "ledger", new LedgerMessageHandler() },
            { "UspesnoValidiranBlock", new ValidatedBlockMessageHandler() },
            { "ValidHash", new ValidHashMessageHandler() }
                
            // Add new handlers here as needed
        };
        }

        public async Task ProcessMessagesAsync(byte[] bufferRecv, ArraySegment<byte> bufferRecvSegment, EndPoint ep)
        {
            SocketReceiveMessageFromResult res;
            if(ep == null)
            {
                Console.WriteLine("Prazan end point");
            }
            while (true)
            {
                socket.Poll(100000, SelectMode.SelectRead);
                
                res = await MinerSendRecvHandler.RecvFrom(socket, bufferRecvSegment, ep);
                string message = Encoding.UTF8.GetString(bufferRecv, 0, res.ReceivedBytes);

                ConsoleMessageHandler.ServerRecievedMessage(message);

                ProcessMessageContent(message, res);
            }
        }
        public void ProcessMessageContent(string message, SocketReceiveMessageFromResult res)
        {
            if(message == null)
            {
                Console.WriteLine("Nema nista u poruci koja je proslata");
            }
            else
            {
                string[] podaci = message.Split(">");
            
                    if (messageHandlers.TryGetValue(podaci[0].Trim(), out var handler))
                    {
                        try
                        {
                            if (podaci[0].Equals("UspesnoValidiranBlock"))
                            {
                            handler.Handle(podaci[0], res);

                            }
                            else
                            {
                                handler.Handle(podaci[1], res);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error handling message type {podaci[0].Trim()}: {ex.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"No handler found for message type: {podaci[0].Trim()}");
                    }
            }
        }
            
    }
       
    
}
