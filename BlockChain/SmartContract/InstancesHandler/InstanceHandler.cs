using System;
using System.Collections.Generic;
using System.IO;

namespace SmartContractNS.InstancesHandler
{
    internal class InstanceHandler
    {

        private static readonly string FilePath = "../../../../InstanceLog.txt";

        public static void WritingIntoAFile()
        {
            WriteToFileClass.WriteToFile(FilePath);
        }

    }
}