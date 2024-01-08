using MinerNS.InstanceHandlerMiner;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestNinja.MinerTests.MinerInstanceHanndlerTests
{
    internal class MinerInstanceHandlerTest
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
        [TestCase("25000")]
        [TestCase("25001")]
        [TestCase("25002")]
        [TestCase("25003")]
        [TestCase("25004")]
        [TestCase("25005")]
        public void UpdatePortMinerTest(string port)
        {
            
            Assert.DoesNotThrow(() => InstanceHandlerMiner.UpdatePort(port));
        }

        [Test]
        public void ReadPortMinerEmpyInputStringTest()
        {
            Assert.Throws<FormatException>(() => InstanceHandlerMiner.ReadPort());
        }
    }
}
