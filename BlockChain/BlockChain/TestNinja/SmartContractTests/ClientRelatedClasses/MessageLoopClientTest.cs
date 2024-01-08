using SmartContractNS.SmartContractClasses.ClientReletedClasses;
using SmartContractNS.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.ClientRelatedClasses
{
    public class MessageLoopClientTest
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
        public void MsgLoopClientCheck()
        {
            FinishedSocket finshedSocket = new FinishedSocket(25000, "client1");
            finshedSocket.socketName = null;
            MessageLoopClient.StartMessageLoopClient(finshedSocket);
            string expectedMessage = "Nema socketa nad kojim moze da se primeni";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
