using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses
{
    internal class StandardMessage
    {
        public static void ClientSent(byte[] bytes, int byteCount)
        {
            string message = Encoding.UTF8.GetString(bytes, 0, byteCount);

            Console.WriteLine($"CLIENT: \"{message}\".");
        }

        public static void MinerSent(byte[] bytes, int byteCount)
        {
            string message = Encoding.UTF8.GetString(bytes, 0, byteCount);

            Console.WriteLine($"MINER: \"{message}\".");
        }

        public static void SocketErrorInitialize(string socket)
        {
            Console.WriteLine($"{socket} is not initialized");
        }
    }
}
