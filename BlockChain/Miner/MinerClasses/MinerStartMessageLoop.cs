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
                        
                        s.Poll(100000, SelectMode.SelectRead);
                        res = await MinerSendRecvHandler.RecvFrom(s, buffer_recv_segement, ep);
                        string message = Encoding.UTF8.GetString(buffer_recv, 0, res.ReceivedBytes);
                        Console.WriteLine("Server sent: " + message);
                        string[] podaci = message.Split(">");
                       
                        

                        if (podaci[0].Trim().Equals("ledger"))
                        {
                        string rawHash = Hashing_Function.ComputeSha256Hash(podaci[1]);
                        Console.WriteLine("HASH: " + rawHash);
                        string validHash = MatematickiZadatakClass.MatematickiZadatak(rawHash);

                        await MinerSendRecvHandler.Send(Encoding.UTF8.GetBytes("hash|" + validHash), s, res.RemoteEndPoint);
                        }
                        else if(podaci[0].Trim().Equals("UspesnoValidiranBlock"))
                        {
                            Console.ForegroundColor= ConsoleColor.Green;
                            Console.WriteLine("Uspesno Validiran Blok");
                            Console.ResetColor();

                            Miner.BitCoinAmount += 20;
                        }else if (podaci[0].Trim().Equals("ValidHash"))
                        {
                            
                            int count = BlockChain.blockChain.Count;


                            BlockChain.blockChain.Add(new Block(
                                 count == 0 ? "NoPreviousHash" : BlockChain.blockChain[count - 1].currentHashID,
                                 podaci[1].Trim()
                            ));


                        }
                        

                    }
                });

            }
            catch (Exception) { }
        }
    }
}
