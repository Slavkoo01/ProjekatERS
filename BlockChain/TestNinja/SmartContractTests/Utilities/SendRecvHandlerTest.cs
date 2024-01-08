using SmartContractNS.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.Utilities
{
    public class SendRecvHandlerTest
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
            EndPoint ep = null;
            byte[]? buffer_recv = new byte[4096];
            socket = null;
            SendRecvHandler.SendTo(socket, ep, buffer_recv);
            string expectedMeesage = "Socket je null";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMeesage, actualMessage);


        }
    }
}
