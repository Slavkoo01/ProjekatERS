using SmartContractNS.SmartContractClasses.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.ClientReletedClasses
{
    internal class ClearFileClass : IClearFile
    {
        public void ClearFile(string FilePath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FilePath, false))
                {
                    writer.Write("");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }
        }
    }
}
