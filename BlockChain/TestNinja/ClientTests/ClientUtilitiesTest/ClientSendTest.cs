using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace TestNinja.ClientTests.ClientUtilitiesTest
{
    internal class ClientSendTest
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
        [TestCase(500, "tom", 25000)]
        [TestCase(100, "brady", 25001)]
        [TestCase(300, "Matt", 25002)]
        [TestCase(5009, "Damon", 25003)]
        [TestCase(262, "Gronkowski", 25004)]
        public void Test1(int novac, string idKlijenta, int port)
        {
            Client client = new Client(novac, idKlijenta, port);
            client.Send(Encoding.UTF8.GetBytes("222"));

            string expectedMessage = "Socket u Send je null, dzaba smo krecili";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);


        }
    }
}
