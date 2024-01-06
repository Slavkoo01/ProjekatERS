using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.Interfaces
{
    internal interface IWriteToFile
    {
        void WriteToFile(string StartMessage, string FilePath);
    }
}
