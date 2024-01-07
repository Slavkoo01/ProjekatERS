using MinerNS.MinerClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests
{
    public class BlockTest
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
        [TestCase("234", "253")]
        [TestCase("tom", "brady")]
        [TestCase("mike", "mccarthy")]
        [TestCase("5123423", "####")]
        [TestCase("`````", "%)_")]
        public void Test1(string prev, string curr)
        {
            Block block = new Block(prev, curr);
            string actualValue = block.ToString();
            string expectedValue = "PrevID: " + prev;
            StringAssert.StartsWith(expectedValue, actualValue);
        }
    }
}
