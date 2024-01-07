using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.ClientReletedClasses;
using SmartContractNS.SmartContractClasses.Interfaces;
using SmartContractNS.Utilities;

namespace SmartContractNS.SmartContractClasses.MinerReletedClasses
{
    public class MessageLoopMiner
    {
        //Funkcija koja se izvrsava u pozadini i omogucava komunikaciju sa minerima
        public static void StartMessageLoopMiner(FinishedSocket fs)
        {
            if(fs.socket == null)
            {
                Console.WriteLine("Prosledjeni socket je null");
            }
            else
            {
                InfoClient ic = null;
                ErrorHandling.CheckSocketInitialization(fs.socket, fs.socketName);
                try
                {
                    byte[]? buffer_recv = new byte[4096];
                    ArraySegment<byte> buffer_recv_segement = new ArraySegment<byte>(buffer_recv);
                
                    _ = Task.Run(async () =>
                    {
                        while (true)
                        {
                            SocketReceiveMessageFromResult res = await SendRecvHandler.RecvFrom(fs.socket, buffer_recv_segement, fs.ep);

                            if (fs.ep is System.Net.IPEndPoint ipEndPoint)
                            {
                                if (ipEndPoint.Port >= 25006)
                                {
                                
                                
                                    MinerSentClass.MinerSent(buffer_recv, res.ReceivedBytes, fs.socket, res.RemoteEndPoint);


                                }

                            }




                        }
                    });

                }
                catch (SocketException ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
        }

    }

}

