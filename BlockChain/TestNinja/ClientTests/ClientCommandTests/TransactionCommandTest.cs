using ClientNS.ClientClasses;
using ClientNS.ClientClasses.Commands;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests.ClientCommandTests
{
    internal class TransactionCommandTest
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
        public void TransactionNonExistantClientTest()
        {
            Client c = new Client(253, "ben", 25000);
            var mockClient = new Mock<Client> (253, "ben", 25000);
            TransactionClass t = new TransactionClass();
            t.Transaction("1000", "25000", mockClient.Object);
            TransactionCommand transactionCommand = new TransactionCommand(t);
            c = null;
            transactionCommand.Execute(c);
            string expectedMessage = ("Problem kod transakcije, klijent je null");
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }
        [Test]
        [TestCase("ne moze nista osim brojeva")]
        [TestCase("tom brady")]
        [TestCase("22 34")]
        [TestCase("24323 dva dva")]
        [TestCase("53 3#")]
        [TestCase("1523!3")]
        [TestCase("15?")]
        [TestCase("____")]
        [TestCase(")*()(*)")]
        public void TransactionValidAmountFalseTest(string amount)
        {
            var mockClient = new Mock<Client>(253, "ben", 25000);
            TransactionClass t = new TransactionClass();
            t.Transaction("1000", "25000", mockClient.Object);
            TransactionCommand transactionCommand = new TransactionCommand(t);
            Assert.IsFalse(transactionCommand.IsValidAmount(amount));
        }
        [Test]
        [TestCase("12341")]
        [TestCase("11")]
        [TestCase("4")]
        [TestCase("5234265")]
        [TestCase("5243")]
        [TestCase("123456")]
        public void TransactionValidAmountTrueTest(string amount)
        {
            var mockClient = new Mock<Client>(253, "ben", 25000);
            TransactionClass t = new TransactionClass();
            t.Transaction("1000", "25000", mockClient.Object);
            TransactionCommand transactionCommand = new TransactionCommand(t);
            Assert.IsTrue(transactionCommand.IsValidAmount(amount));
        }
    }
}
