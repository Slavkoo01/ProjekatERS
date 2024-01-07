using SmartContractNS.SmartContractClasses.ClientReletedClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.ClientRelatedClasses
{
    internal class CheckTransactionClassTest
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
        [TestCase("neka poruka")]
        public void Test1(string message)
        {

            Assert.Throws<IndexOutOfRangeException>(() => { CheckTransactionClass.CheckTransaction(message); });


        }
    }
}
