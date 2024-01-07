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
    internal class ServerMessageProcessorTest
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
        public void ServerMessageProcessorNullEndPoint()
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            ServerMessageProcessor serverMessageProcessor = new ServerMessageProcessor(socket);

            byte[]? buffer_recv = new byte[4096];
            ArraySegment<byte> buffer_recv_segement = new ArraySegment<byte>(buffer_recv);
            EndPoint ep = null;
            serverMessageProcessor.ProcessMessagesAsync(buffer_recv, buffer_recv_segement, ep);
            string expectedMessage = "Prazan end point";
            string actualMessage = stringWriter.ToString(); 
            StringAssert.Contains(expectedMessage, actualMessage);
        }
        [Test] 
        public void ProcessMessageContentTest()
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            ServerMessageProcessor serverMessageProcessor = new ServerMessageProcessor(socket);

            string message = null;
            SocketReceiveMessageFromResult socketReceiveFromResult = new SocketReceiveMessageFromResult();

            serverMessageProcessor.ProcessMessageContent(message, socketReceiveFromResult);
            string expectedMessage = "Nema nista u poruci koja je proslata";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
