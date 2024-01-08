using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests.ClientUtilitiesTest
{
    internal class ClientCommandsTest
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
        [TestCase("transakc35232")]
        [TestCase("2534")]
        [TestCase("stanjeee")]
        [TestCase("TransAkcijA")]
        [TestCase("clEAR")]
        public void NumberInTheCommandTest(string userInput)
        {
            Client c = new Client(400, "brady", 25000);
            ClientComands clientComands = new ClientComands(c);
            clientComands.CommandOfTheClient(userInput);
            string expectedMessage = "Niste uneli dobru komandu, probajte ponovo.";
            string actualMessage = stringWriter.ToString(); 
            StringAssert.IsMatch(expectedMessage, actualMessage);   
        }
    }
}
