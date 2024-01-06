using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace SmartContractNS.SmartContractClasses
{
    internal class MinerSentClass
    {
        public static async void MinerSent(byte[] bytes, int byteCount, Socket s, EndPoint ep)
        {

            string message = Encoding.UTF8.GetString(bytes, 0, byteCount);
            MinerMessageProcessor minerMessageProcessor = new MinerMessageProcessor();
            string[] podaci = message.Split("|");

            if (podaci[0].Equals("pocetniMiner"))
            {
                Console.WriteLine("POCETNI MESSAGE MINER: " + message);
                SmartContract.workingMiners.Add(new InfoMiner(podaci[1].Trim(), podaci[2].Trim(), ep, s,"socketName_0"));
                minerMessageProcessor.WriteMessageToFile(message);
            }
            else if (podaci[0].Trim().Equals("hash"))
            {
                Console.WriteLine("HASH: " + podaci[1].Trim());
                await SendRecvHandler.SendTo(s, ep, Encoding.UTF8.GetBytes("UspesnoValidiranBlock"));
                foreach (var miner in SmartContract.workingMiners)
                {
                    await SendRecvHandler.SendTo(s, miner.ep, Encoding.UTF8.GetBytes("ValidHash>" + podaci[1].Trim()));
                }
            }

        
        }
    }
}
