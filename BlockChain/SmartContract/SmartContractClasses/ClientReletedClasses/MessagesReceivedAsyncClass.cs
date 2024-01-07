using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.MinerReletedClasses;
using SmartContractNS.Utilities;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    public class MessagesReceivedAsyncClass
    {
        public static async Task MessagesRecevedAsync(byte[] bytes, int byteCount, FinishedSocket fs, EndPoint ep)
        {
            string message = Encoding.UTF8.GetString(bytes, 0, byteCount);
            if(byteCount <= 0)
            {
                Console.WriteLine("Broj bajtova u poslatoj poruci nije pozitivan broj");
            }
            string[] podaci = message.Split("|");
            if (podaci[0].Equals("pocetni"))
            {
                
                SmartContract.recepients.Add(new InfoClient(podaci[1], podaci[2], podaci[3], ep, fs.socket));
                Console.WriteLine($"POCETNI MESSAGE CLIENT: \"{message}\".");    

            }
            else if (podaci[0].Equals("trans"))
            {
                
                if (CheckTransactionClass.CheckTransaction(message))      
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
                    
                }

            }
            
        }
    }
}
