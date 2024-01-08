using SmartContractNS.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.Utilities
{
    internal class ErrorHandlingTest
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
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            string socketName = "";
            ErrorHandling.CheckSocketInitialization(socket, socketName);
            string expectedMessage = "Ime socketa je pazan string";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);

        }
    }
}
