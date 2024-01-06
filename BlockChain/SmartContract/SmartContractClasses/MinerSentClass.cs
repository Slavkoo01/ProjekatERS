using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses
{
    internal class MinerSentClass
    {
        public static void MinerSent(byte[] bytes, int byteCount)
        {

            
            string message = Encoding.UTF8.GetString(bytes, 0, byteCount);
            MinerMessageProcessor minerMessageProcessor = new MinerMessageProcessor();
            string[] podaci = message.Split("|");

            if (podaci[0].Equals("pocetniMiner")) 
            {
                minerMessageProcessor.WriteMessageToFile(message);
            }

        }
    }
}
