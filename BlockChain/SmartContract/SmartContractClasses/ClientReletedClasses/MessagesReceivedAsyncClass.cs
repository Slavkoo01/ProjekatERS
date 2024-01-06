using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    internal class MessagesReceivedAsyncClass
    {
        public static async Task MessagesRecevedAsync(byte[] bytes, int byteCount, FinishedSocket fs, EndPoint ep
            , StartMessageProcessor processor)
        {
            string message = Encoding.UTF8.GetString(bytes, 0, byteCount);
            string[] podaci = message.Split("|");
            if (podaci[0].Equals("pocetni"))
            {
                StartingInfoClass.StartingInfo(message, processor,ep);     //usolidjeno
                //StartingInfo(message);
            }
            else if (podaci[0].Equals("trans"))
            {
                //Console.WriteLine("TRANSAKCIJA:");

                //if (CheckTransaction(message))
                if (CheckTransactionClass.CheckTransaction(message, processor))      //usolidjeno
                {
                    Ledger.ledger = Ledger.ledger + message + "\n";
                    

                    await SendRecvHandler.SendTo(fs.socket, ep, Encoding.UTF8.GetBytes("Successful Transaction"));
                    foreach(var rec in SmartContract.recepients)
                    {
                        if(rec.port == GlobalData.targetPort){
                            await SendRecvHandler.SendTo(fs.socket, rec.ep, Encoding.UTF8.GetBytes($"Dobili ste: {podaci[3]}"));
                            GlobalData.targetPort = -1;
                        }
                    }
                    
                }
                else
                {
                    SendRecvHandler.SendTo(fs.socket, ep, Encoding.UTF8.GetBytes("Failed Transaction"));
                    //Console.WriteLine("FALSE:");
                }

            }
            else
            {
                //ClientSent(message);
                ClientSentClass.ClientSent(message);        //usolidjeno
            }
        }
    }
}
