using SmartContractNS.SmartContractClasses.MinerReletedClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartContractNS.SmartContractClasses.Commands
{
    public class LedgerCommandHandler : ICommandHandler
    {
        public void Handle()
        {
            ConsoleMessageHandler.ViewLedger(Ledger.ledger);           
        }
    }
}
