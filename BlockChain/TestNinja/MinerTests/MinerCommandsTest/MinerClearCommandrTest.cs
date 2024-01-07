using MinerNS.MinerClasses.Commands;
using MinerNS.MinerClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests.MinerClassesTest
{
    internal class MinerClearCommandrTest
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
        [TestCase("tom", 25007)]
        [TestCase("brady", 25008)]
        [TestCase("JJ", 25009)]
        [TestCase("Watt", 25010)]
        public void MinerClearTerminalTest(string id, int port)
        {
            ClearCommandM clearCommandM = new ClearCommandM();
            Miner miner = new Miner(id, port);
            clearCommandM.Execute(miner);
            string expectedValue = "Konzola je presumerena zbog unit testa";
            string actualValue = stringWriter.ToString();
            StringAssert.Contains(expectedValue, actualValue);

        }
    }
}
