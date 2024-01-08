using SmartContractNS.SmartContractClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests
{
    internal class SmartContractCommandsTest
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
        [TestCase("transakcionen")]
        [TestCase("stannnje")]
        [TestCase("TrANsakCiJA")]
        [TestCase("cleaR")]
        [TestCase("CLEar")]
        [TestCase("Ccl#####ar")]
        [TestCase("Traneakcija")]
        [TestCase("cl3ar")]
        public void IsCommandExisting(string userInput)
        {
            SmartContract smartContact = new SmartContract();
            smartContact.Commands(userInput);
            string expectedMessage = $"No handler found for command: {userInput}";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
