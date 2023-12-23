using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.InstanceHandler
{
    internal class InstanceHandlerClient
    {
        private static readonly string FilePath = "../../../../InstanceLog.txt";

        public static void UpdatePort(string data)
        {
            try
            {
                
                using (StreamWriter writer = new StreamWriter(FilePath, false))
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

        public static int ReadPort()
        {
            string portClient = "";
            string portMiner = "";
            try
            {
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    while (!reader.EndOfStream)
                    {                       
                        string[] parts = reader.ReadLine().Split('|');
                        portClient = parts[0].Trim();
                        portMiner = parts[1].Trim();

                        Console.WriteLine(portClient);
                    }
                }
                int portClientInt = int.Parse(portClient) + 1;

                string Update = "";
                Update += portClientInt.ToString() + "|" + portMiner;
                UpdatePort(Update);
                              
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading from file: {ex.Message}");
            }
            return int.Parse(portClient);

        }
    }
}
