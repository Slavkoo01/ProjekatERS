using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests
{
   /* internal class ClientInitializeTest
    {
        //private static readonly ClientInitialize clientInitialize = new ClientInitialize();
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
        [TestCase(25000)]
        [TestCase(25001)]
        [TestCase(25002)]
        [TestCase(25003)]
        [TestCase(25004)]
        public void InitializeIsTheEndPointSameTest(int p)
        {
            IPAddress ipAddress = IPAddress.Loopback;
            int port = p;
            //SocketAndEndPoint retVal = clientInitialize.Initialize(ipAddress, port);
            EndPoint ep = new IPEndPoint(ipAddress, port);
            Assert.AreEqual(ep, retVal.ep);
        }
    }*/
}
