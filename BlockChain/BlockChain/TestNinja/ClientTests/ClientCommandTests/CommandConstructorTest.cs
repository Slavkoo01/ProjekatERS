using ClientNS.ClientClasses;
using ClientNS.ClientClasses.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace TestNinja.ClientTests.ClientCommandTests
{
    internal class CommandConstructorTest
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
        public void CommandConstructorRightParameterTest()  //string amount, string target, Client client
        {
            TransactionClass transaction = new TransactionClass();
            transaction = null;
            CommandClass commandClass = new CommandClass(transaction);
            string expectedMessage = "Prosledjena transakcija nije validna";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
