using SmartContractNS.SmartContractClasses.ClientReletedClasses;
using SmartContractNS.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.ClientRelatedClasses
{
    internal class MessageReceivedAsyncTest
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
        [TestCase(0)]
        public void Test1(int byteCount)
        {
            byte[]? buffer_recv = new byte[4096];
            //ArraySegment<byte> buffer_recv_segement = new ArraySegment<byte>(buffer_recv);
            FinishedSocket socket = new FinishedSocket(25000, "tb12");
            EndPoint ep = null;
            MessagesReceivedAsyncClass.MessagesRecevedAsync(buffer_recv, byteCount, socket, ep);
            string expectedMessage = "Broj bajtova u poslatoj poruci nije pozitivan broj";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);


        }
    }
}
