using ClientNS.ClientClasses.Commands;
using MinerNS.MinerClasses;
using MinerNS.MinerClasses.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests.MinerClassesTest
{
    internal class MinerBalanceCommandTest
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
        public void Test1(string id, int port)
        {

            BalanceCommandM balanceCommandM = new BalanceCommandM();
            Miner miner = new Miner(id, port);
            balanceCommandM.Execute(miner);
            string expectedMessage = "Imate 0 BitCoina";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
            
        }
    }
}
