using ClientNS.ClientClasses;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TestNinja.ClientTests
{
    internal class CommandClassTest
    {
        private static readonly CommandClass commandClass = new CommandClass();
        private static readonly TransactionClass transactionClass = new TransactionClass();
        private static readonly Client client = new Client();
        private static readonly StateClass stateClass = new StateClass(); 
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
            commandClass.Command(userInput, transactionClass, client, stateClass);

            string actualMessage = stringWriter.ToString();

            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
