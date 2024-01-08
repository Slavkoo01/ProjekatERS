using ClientNS.ClientClasses;
using MinerNS.MinerClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests
{
    internal class StartMessageLoopTest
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
        public void StartMessageLoopNullSocketTest()
        {
            Socket socket = null;
            EndPoint ep  = null;
            MinerStartMessageLoop.StartMessageLoop(socket, ep);
            string expectedMessage = "StartMessageLoop: Client is not initialized. Call Initialize method first.";
            string actualMessage = stringWriter.ToString();

            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
