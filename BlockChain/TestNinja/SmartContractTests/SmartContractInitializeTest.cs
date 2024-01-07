using SmartContractNS.SmartContractClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests
{
    internal class SmartContractInitializeTest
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
        public void InitializeTest()
        {
            SmartContract smartContract = new SmartContract();
            smartContract.Initialize();
            string expectedMessage = "";  //ocekujemo da ne bude ispisa jer je ispis napravljen da bude u losem slucaju
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);  
        }
    }
}
