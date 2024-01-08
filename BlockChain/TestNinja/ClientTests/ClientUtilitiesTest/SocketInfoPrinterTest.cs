using ClientNS.ClientClasses.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests.ClientUtilitiesTest
{
    internal class SocketInfoPrinterTest
    {
        private static readonly SocketInfoPrinter socketInfoPrinter = new SocketInfoPrinter();
        Socket socket = null;
        private StringWriter stringWriter;

        [SetUp]
        public void Setup()
        {
            stringWriter = new StringWriter();
            Console.SetOut(stringWriter);
        }
        public void TearDown()
        {
            stringWriter.Dispose();
            Console.SetOut(Console.Out);
        }

        [Test]
        public void Test1()
        {
            string expectedMessage = "Socket is null.\r\n";
            SocketInfoPrinter.PrintSocketInfo(socket);
            string actualMessage = stringWriter.ToString();
            Assert.AreEqual(expectedMessage, actualMessage);
        }
    }
}
