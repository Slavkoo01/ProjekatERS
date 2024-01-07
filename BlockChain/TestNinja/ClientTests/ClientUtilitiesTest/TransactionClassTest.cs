using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestNinja.ClientTests.ClientUtilitiesTest
{
    internal class TransactionClassTest
    {

        private Client client;
        private static readonly TransactionClass transactionClass = new TransactionClass();
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        [TestCase("500", "25000")]
        [TestCase("20", "25001")]
        [TestCase("3010", "25002")]
        [TestCase("942", "25003")]
        [TestCase("532", "25004")]
        public void TransactionExceptionCheck(string amount, string target)
        {
            int amountInt = int.Parse(amount);
            int targetInt = int.Parse(target);
            client = new Client(amountInt, "tom", targetInt);
            Assert.DoesNotThrow(() => transactionClass.Transaction(amount, target, client));
        }
    }
}
