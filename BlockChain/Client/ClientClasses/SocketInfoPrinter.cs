using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.ClientClasses
{
    public class SocketInfoPrinter
    {
        public static void PrintSocketInfo(Socket socket)
        {
            if (socket == null)
            {
                Console.WriteLine("Socket is null.");
                return;
            }

         //  Console.WriteLine($"Socket Information:");
          //  Console.WriteLine($"Local EndPoint: {socket.LocalEndPoint}");
          //  Console.WriteLine($"Remote EndPoint: {socket.RemoteEndPoint}");
          //  Console.WriteLine($"Socket Type: {socket.SocketType}");
          //  Console.WriteLine($"Protocol Type: {socket.ProtocolType}");
          //  Console.WriteLine($"Connected: {socket.Connected}");
          //  Console.WriteLine($"Blocking: {socket.Blocking}");
          //  Console.WriteLine($"IsBound: {socket.IsBound}");
          //  Console.WriteLine($"Available: {socket.Available}");
           // Console.WriteLine($"ExclusiveAddressUse: {socket.ExclusiveAddressUse}");
           // Console.WriteLine($"Poll: {socket.Poll(1000, SelectMode.SelectRead)}");
        }
    }
}
