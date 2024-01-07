using System;
using System.Collections.Generic;
using System.IO;

namespace SmartContractNS.InstancesHandler
{
    public class InstanceHandler
    {

        //private static readonly string FilePath = "../../../../InstanceLog.txt";

        public static void WritingIntoAFile(string FilePath)
        {
            if (!FilePath.Contains("/"))
            {
                Console.WriteLine("File path is invalid, it doesn't contain frontslash character");
            }
            WriteToFileClass.WriteToFile(FilePath);
        }

    }
}