using ClientNS.ClientClasses;
using ClientNS.ClientClasses.Commands;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TestNinja.ClientTests.ClientUtilitiesTest
{
    internal class CommandClassTest
    {
        private static readonly TransactionClass transactionClass = new TransactionClass();
        private static readonly CommandClass commandClass = new CommandClass(transactionClass);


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

        [TestCase("Nesto")]
        [TestCase("touchdown")]
        [TestCase("krecenje")]
        [TestCase("gletovanje")]
        [TestCase("superbowl")]
        public void CommandClassNestoTest(string givenMessage)
        {
            string expectedMessage = "Niste uneli dobru komandu, probajte ponovo.";
            string userInput = givenMessage;
            Client client = new Client(500, "tom brady", 25000);
            commandClass.Command(userInput, client);

            string actualMessage = stringWriter.ToString();

            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
