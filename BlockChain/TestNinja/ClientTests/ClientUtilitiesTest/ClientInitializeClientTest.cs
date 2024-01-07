using ClientNS.ClientClasses;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses.IClient;

namespace TestNinja.ClientTests.ClientUtilitiesTest
{

    internal class ClientInitializeClientTest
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
        [TestCase(250, "Ben Affleck", 25000)]
        [TestCase(423, "Harrison Ford", 25001)]
        [TestCase(1, "Rob Zombie 666", 25002)]
        [TestCase(300, "Mike McCarthty 25", 25003)]
        [TestCase(300, "Paladin wow", 25004)]
        public void Test1(int novac, string id, int port)
        {
            Client client = new Client(novac, id, port);
            client.InitializeClient();
            string expectedMessage = "Socket se inizijalizovao.";
            string actualMessage = stringWriter.ToString();

            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
