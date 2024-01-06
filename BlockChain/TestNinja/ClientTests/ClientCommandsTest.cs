using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests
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

        [TestCase("transakcija666")]
        [TestCase("Tom Brady 12")]
        [TestCase("Napoleon")]
        [TestCase("4")]
        [TestCase("James Marsden")]
        public void CommandOfTheClientTest(string nameOfTheCommand)
        {
            Client client = new Client();   
            ClientComands clientComands = new ClientComands(client);
            clientComands.CommandOfTheClient(nameOfTheCommand);

            string expecedValue = "Niste uneli dobru komandu, probajte ponovo."; 
            string actualMessage = stringWriter.ToString();

            StringAssert.Contains(expecedValue, actualMessage);
            

        }
    }
}
