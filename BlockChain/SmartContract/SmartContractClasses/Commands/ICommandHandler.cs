using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.Commands
{
    internal interface ICommandHandler
    {
        void Handle();
    }
}
