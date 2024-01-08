using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.InstancesHandler
{
    public class WriteToFileClass
    {
        public static void WriteToFile(string FilePath)
        {
            try
            {
                if (!FilePath.Contains("/"))
                {
                    Console.WriteLine("File path is invalid, it doesn't contain frontslash character");
                }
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
