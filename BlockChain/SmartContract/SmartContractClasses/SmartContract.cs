using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses
{
    public class SmartContract
    {
        public const int PORT = 25000;
        public const int PORT2 = 25001;

        private Socket? socket;
        private Socket? socket_miner;

        private EndPoint? ep;
        private EndPoint? ep_miner;

        private byte[]? buffer_recv;
        private ArraySegment<byte> buffer_recv_segement;

        public void Initialize()
        {
            buffer_recv = new byte[4096];
            buffer_recv_segement = new ArraySegment<byte>(buffer_recv);
            ep = new IPEndPoint(IPAddress.Any, PORT);
            ep_miner = new IPEndPoint(IPAddress.Any, PORT2);

            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket_miner = new Socket(AddressFamily.InterNetwork, SocketType.Dgram,ProtocolType.Udp);
     
            socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);
            socket_miner.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);
            
            socket.Bind(ep);
            socket_miner.Bind(ep_miner);
        }
        public void StartMessageLoopClient()
        {
            if (socket == null)
            {
                Console.WriteLine("socket is not initialized");
                return;
            }
            try
            {
            _ = Task.Run(async () =>
            {
                SocketReceiveMessageFromResult res;
                while (true)
                {
                    res = await socket.ReceiveMessageFromAsync(buffer_recv_segement, SocketFlags.None, ep);

                    string message = Encoding.UTF8.GetString(buffer_recv, 0, res.ReceivedBytes);

                    Console.WriteLine($"CLIENT: \"{message}\".");
                    await SendTo(res.RemoteEndPoint, Encoding.UTF8.GetBytes("Hello back from miner server!"));
                }
            });
            }
            catch (SocketException ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }
        public void StartMessageLoopMiner()
        {
            if (socket_miner == null)
            {
                Console.WriteLine("socket is not initialized");
                return;
            }
            try
            {
                _ = Task.Run(async () =>
                {
                    SocketReceiveMessageFromResult res;
                    while (true)
                    {
                        res = await socket_miner.ReceiveMessageFromAsync(buffer_recv_segement, SocketFlags.None, ep_miner);

                        string message = Encoding.UTF8.GetString(buffer_recv, 0, res.ReceivedBytes);

                        Console.WriteLine($"MINER: \"{message}\".");
                        await SendTo(res.RemoteEndPoint, Encoding.UTF8.GetBytes("Hello back from miner server!"));
                        
                       
                    }
                });
            }
            catch (SocketException ex) {  Console.WriteLine($"Error: {ex.Message}"); }
        }
        public async Task SendTo(EndPoint recipient, byte[] data)
        {
            
            var s = new ArraySegment<byte>(data);
            await socket.SendToAsync(s, SocketFlags.None, recipient);

            
        }
    }

}

