using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.Interfaces
{
    internal interface IConnectedClientsList
    {
        List<InfoClient> ConnectedClientsList(string FilePath);
    }
}
