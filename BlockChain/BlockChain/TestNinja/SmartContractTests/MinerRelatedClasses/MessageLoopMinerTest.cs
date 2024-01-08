using SmartContractNS.SmartContractClasses.MinerReletedClasses;
using SmartContractNS.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.MinerRelatedClasses
{
    public class MessageLoopMinerTest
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
            FinishedSocket fs = new FinishedSocket(25007, "mike");
            fs.socket = null;
            MessageLoopMiner.StartMessageLoopMiner(fs);
            string expectedMessage = "Prosledjeni socket je null";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
            

        }
    }
}
