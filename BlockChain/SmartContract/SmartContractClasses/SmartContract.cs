using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using SmartContractNS.SmartContractClasses.Interfaces;

namespace SmartContractNS.SmartContractClasses
{
    public class SmartContract : ISmartContract
    {
        private List<FinishedSocket> clients = new List<FinishedSocket>();
        private List<FinishedSocket> miners = new List<FinishedSocket>();

        public void Initialize()
        {
            clients.Add(new FinishedSocket(25000, "socket_0"));
            miners.Add(new FinishedSocket(25001, "socket_miner_0"));

        }



        public void Start()
        {
            MessageLoop.StartMessageLoop(clients[0]);
            MessageLoop.StartMessageLoop(miners[0]);
        }


    }

}

