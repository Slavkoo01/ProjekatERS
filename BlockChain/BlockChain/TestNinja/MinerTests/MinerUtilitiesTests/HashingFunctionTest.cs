using MinerNS.MinerClasses.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests.MinerUtilitiesTests
{
    internal class HashingFunctionTest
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
        [TestCase("Most Random")]
        [TestCase("Mister Lembani")]
        [TestCase("George Clooney")]
        [TestCase("Bernard Montgomey")]
        [TestCase("Douglas MacArthur")]
        public void HashingFuncTest(string message)
        {
            Assert.IsNotEmpty(Hashing_Function.ComputeSha256Hash(message));
            
        }
    }
}
