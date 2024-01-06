using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.InstancesHandler
{
    internal class WriteToFileClass
    {
        public static void WriteToFile(string FilePath)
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
