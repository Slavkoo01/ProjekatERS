using SmartContractNS.SmartContractClasses.MinerReletedClasses;
using SmartContractNS.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.MinerRelatedClasses
{
    internal class MinerSentClassTest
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
            byte[]? buffer_recv = new byte[4096];
            int byteCount = 0;
            Socket socket = null;
            EndPoint ep = null;
            MinerSentClass.MinerSent(buffer_recv, byteCount, socket, ep);
            string expectedMessage = "Poruka je neadekvatne duzine";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);


        }
    }
}
