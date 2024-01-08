using ClientNS.ClientClasses;
using ClientNS.ClientClasses.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests.ClientCommandTests
{
    internal class BallanceCommandTest
    {
        private static readonly BalanceCommand balanceCommand = new BalanceCommand();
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
        [TestCase(52)]
        [TestCase(523)]
        [TestCase(3)]
        [TestCase(35234)]
        [TestCase(1000)]
        public void BallanceCommandMoneyTest(int novac)
        {
            string expectedMessage = "Your account balance is: " + novac + " BitCoina\r\n";
            Client client = new Client(novac, "tom", 25000);
            balanceCommand.Execute(client);
            string actualMessage = stringWriter.ToString();
            Assert.AreEqual(expectedMessage, actualMessage);
        }
    }
}
