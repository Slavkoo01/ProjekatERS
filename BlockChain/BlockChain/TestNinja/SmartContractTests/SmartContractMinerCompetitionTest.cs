using SmartContractNS.SmartContractClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests
{
    internal class SmartContractMinerCompetitionTest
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
        public void MinerCompetitionTest()
        {
            SmartContract smartContract = new SmartContract();
            //smartContract.MinerCompetition();
            Assert.DoesNotThrow(() => smartContract.MinerCompetition());    
        }
    }
}
