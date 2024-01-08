using MinerNS.MinerClasses.Utilities;
using Moq;
using NUnit.Framework.Constraints;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestNinja.MinerTests.MinerUtilitiesTests
{
    public class MinerSendRecvHandlerTest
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
        [TestCase("pras223`````ilda")]
        [TestCase("plu%%%mmet")]
        [TestCase("jesen-%!$#^")]
        [TestCase("mikro23523fon")]
        [TestCase("5125 #@$@")]
        public void MinerSendTest(string Data)
        {
            MinerSendRecvHandler minerSendRecvHandler = new MinerSendRecvHandler();
            byte[] data = Encoding.UTF8.GetBytes(Data);
            Socket socket = null;
            EndPoint endPoint = null;
            string expectedMessage = "Nema na koji socket da posalje";
            MinerSendRecvHandler.Send(data, socket, endPoint);
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);



        }
        [Test]
        [TestCase(25007)]
        [TestCase(25008)]
        [TestCase(25009)]
        [TestCase(25010)]
        public void MinerRecvTest(int port)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            EndPoint remoteEndPoint = new IPEndPoint(IPAddress.Loopback, port);
            ArraySegment<byte> buffer = new ArraySegment<byte>(new byte[1024]);

            socket = null;
            MinerSendRecvHandler.RecvFrom(socket, buffer, remoteEndPoint);
            string expectedMessage = "Nema sa kog socketa da primi poruku ";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);

        }
        [Test]
        [TestCase(250070)]
        [TestCase(25009798)]
        [TestCase(2509989)]
        [TestCase(25080080)]
        [TestCase(1111111)]
        public void MinerPortOutOfRange(int port)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            ArraySegment<byte> buffer = new ArraySegment<byte>(new byte[1024]);

            socket = null;

            Assert.Throws<ArgumentOutOfRangeException>(() => { EndPoint remoteEndPoint = new IPEndPoint(IPAddress.Loopback, port); });
            
            //MinerSendRecvHandler.RecvFrom(socket, buffer, remoteEndPoint);

        }
        
    }
}
