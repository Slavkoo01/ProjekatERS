using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.InstanceHandlerClient
{
    internal class UpdatePortClass
    {
        public void UpdatePort(string data, string filePath)
        {
            try
            {

                using (StreamWriter writer = new StreamWriter(filePath, false))
                {
                    writer.WriteLine(data);
                    Console.WriteLine(data);
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }
        }
    }
}
