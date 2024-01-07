using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests.ClientUtilitiesTest
{
    internal class StartMessageLoopTest
    {
        private static readonly ClientStartMessageLoopTest clientStartMessageLoop = new ClientStartMessageLoopTest();
        private Socket s = null;
        private EndPoint ep = null;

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
        public void ClientStartMessageClientNotInitializedTest()
        {
            ClientStartMessageLoop.StartMessageLoop(s, ep);
            string expectedMessage = "StartMessageLoop: Client is not initialized. Call Initialize method first.\r\n";
            string actualMessage = stringWriter.ToString();
            Assert.AreEqual(expectedMessage, actualMessage);
        }
    }
}
