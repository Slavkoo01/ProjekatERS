using ClientNS.ClientClasses;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestNinja.ClientTests.ClientUtilitiesTest
{
    internal class ClientSendRecvHandlerTest
    {
        [SetUp]
        public void Setup()
        {
            // Redirect console output to StringWriter
            Console.SetOut(new StringWriter());
            Console.SetError(new StringWriter());
        }

        [TearDown]
        public void TearDown()
        {
            // Reset console output to default
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
            Console.SetError(new StreamWriter(Console.OpenStandardError()));
        }

        [Test]
        [TestCase("5213412")]
        [TestCase("tom")]
        [TestCase("hardy")]
        [TestCase("brady")]
        [TestCase("!@#$%^^&&")]
        public async Task Test1(string data)
        {
            byte[] testData = Encoding.UTF8.GetBytes(data);
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            EndPoint ep = new IPEndPoint(IPAddress.Loopback, 25000);
            //ClientSendRecvHandler clientSendRecvHandler = new ClientSendRecvHandler();
            //clientSendRecvHandler.Send(testData, socket, ep);
            Assert.IsNotNull(ClientSendRecvHandler.Send(testData, socket, ep));

        }

        [Test]
        [TestCase(25001)]
        [TestCase(25002)]
        [TestCase(25003)]
        [TestCase(25004)]
        [TestCase(25005)]
        public async Task RecvFromAsync_ValidData_ReturnsResult(int port)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            EndPoint remoteEndPoint = new IPEndPoint(IPAddress.Loopback, port);
            ArraySegment<byte> buffer = new ArraySegment<byte>(new byte[1024]);

            // Assert
            Assert.IsNotNull(ClientSendRecvHandler.RecvFrom(socket, buffer, remoteEndPoint));

        }
    }
}
