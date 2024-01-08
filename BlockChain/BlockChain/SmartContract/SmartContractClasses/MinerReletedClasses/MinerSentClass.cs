using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.Utilities;


namespace SmartContractNS.SmartContractClasses.MinerReletedClasses
{
    public class MinerSentClass
    {
        public static async void MinerSent(byte[] bytes, int byteCount, Socket s, EndPoint ep)
        {
            if(byteCount <= 0)
            {
                Console.WriteLine("Poruka je neadekvatne duzine");
            }
            else
            {
                string message = Encoding.UTF8.GetString(bytes, 0, byteCount);
            
                string[] podaci = message.Split("|");

                if (podaci[0].Equals("pocetniMiner"))
                {
                    ConsoleMessageHandler.InitialMessageMiner(message);
                    SmartContract.workingMiners.Add(new InfoMiner(podaci[1].Trim(), podaci[2].Trim(), ep, s));
                
                }
                else if (podaci[0].Trim().Equals("hash"))
                {
                    ConsoleMessageHandler.HashPreview(podaci[1].Trim());
                    
                    await SendRecvHandler.SendTo(s, ep, Encoding.UTF8.GetBytes("UspesnoValidiranBlock"));
                    foreach (var miner in SmartContract.workingMiners)
                    {
                        await SendRecvHandler.SendTo(s, miner.ep, Encoding.UTF8.GetBytes("ValidHash>" + podaci[1].Trim()));
                    }
                }
            }


        }
    }
}
