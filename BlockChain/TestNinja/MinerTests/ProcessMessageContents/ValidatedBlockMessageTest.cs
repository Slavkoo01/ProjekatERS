using MinerNS.MinerClasses.ProcessMessageContents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests.ProcessMessageContents
{
    internal class ValidatedBlockMessageTest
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
        [TestCase("2312532154")]
        [TestCase("tom brady")]
        [TestCase("5000 yardi")]
        [TestCase("NFC chamiponship")]
        [TestCase("Lambeau Field")]
        public void ValidatedBlockMessageExceptionTest(string message)
        {
            ValidatedBlockMessageHandler handler = new ValidatedBlockMessageHandler();
            SocketReceiveMessageFromResult res = new SocketReceiveMessageFromResult();
            Assert.DoesNotThrow(() => handler.Handle(message, res));
        }
    }
}
