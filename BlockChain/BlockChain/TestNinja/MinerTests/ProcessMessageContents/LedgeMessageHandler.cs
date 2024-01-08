using MinerNS.MinerClasses.ProcessMessageContents;
using MinerNS.MinerClasses.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests.ProcessMessageContents
{
    internal class LedgeMessageHandler
    {
        private StringWriter stringWriter;

        [SetUp]
        public void Setup()     //Da bi prikupljali ono sto se nalazi na konzoli
        {
            stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

        }
        [TearDown]
        public void TearDown()  //Cistimo bafer
        {
            stringWriter.Dispose();
            Console.SetOut(Console.Out);
        }
        [Test]
        public void Test1()
        {
            LedgerMessageHandler ledgerMessageHandler = new LedgerMessageHandler();
            string messageContent = "tom";
            SocketReceiveMessageFromResult result = new SocketReceiveMessageFromResult();
            //napravljeno je u metodi da uhvati exception ako su ili socket ili endpoint null
            //throw new Exception("socket or res.RemoteEndpoint are null");
            Assert.Throws<Exception>(() => ledgerMessageHandler.Handle(messageContent, result));


        }
    }
}
