using System;
using System.Collections.Generic;
using System.IO;

namespace SmartContractNS.InstancesHandler
{
    internal class InstanceHandler
    {

        private static readonly string FilePath = "../../../../InstanceLog.txt";


        public static void WriteToFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FilePath, false))
                {
                    writer.WriteLine($"25000|25006");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }
        }
    }
}