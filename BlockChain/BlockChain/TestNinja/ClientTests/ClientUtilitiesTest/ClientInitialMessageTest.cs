using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests.ClientUtilitiesTest
{
    internal class ClientInitialMessageTest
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
        [TestCase("tom", -1, 25000)]
        [TestCase("brady", -32, 25000)]
        [TestCase("matthew", -123, 25000)]
        [TestCase("mccounaghey", 0, 25000)]
        [TestCase("alright", -9999, 25000)]
        public async Task IsTheStartingSumOfMoneyNegativeTest1Async(string id, int novac, int port)
        {
            Client client = new Client(500, id, port);
            await client.InitialMessage(id, novac, port);
            string expectedMessage = "Klijent nece bas da pocinje bez imalo novca, nebi imalo smisla";
            string actualMessage = stringWriter.ToString();

            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
