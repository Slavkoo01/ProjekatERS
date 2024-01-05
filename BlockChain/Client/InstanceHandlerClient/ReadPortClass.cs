using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientNS.InstanceHandlerClient
{
    internal class ReadPortClass
    {
        public static int ReadPort(string FilePath, UpdatePortClass updatePortClass)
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
                //UpdatePort(Update);
                updatePortClass.UpdatePort(Update, FilePath);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading from file: {ex.Message}");
            }
            return int.Parse(portClient);
        }
    }
}
