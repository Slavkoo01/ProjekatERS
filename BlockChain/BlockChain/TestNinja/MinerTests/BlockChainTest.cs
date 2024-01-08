using MinerNS.MinerClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests
{
    internal class BlockChainTest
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
        public void Test1()
        {
            BlockChain blockChain = new BlockChain();
            string actualValue = blockChain.ToString();
            string expectedValue = "NoBlocksInBlockChain";
            StringAssert.Contains(expectedValue, actualValue);
        }
    }
}
