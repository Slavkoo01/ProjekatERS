using ClientNS.InstanceHandlerClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.InstanceHandler
{
    public class InstanceHandlerClient
    {
        private static readonly string FilePath = "../../../../InstanceLog.txt";
        private static readonly UpdatePortClass updatePortClass = new UpdatePortClass();

        public static int ReadClientPort()
        {
            return ReadPortClass.ReadPort(FilePath, updatePortClass);
        }

    }
}
