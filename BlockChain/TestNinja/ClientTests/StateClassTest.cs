using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests
{
    internal class StateClassTest
    {
        private static readonly StateClass stateClass = new StateClass();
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
        [TestCase(500)]
        [TestCase(312)]
        [TestCase(5123)]
        [TestCase(1)]
        [TestCase(50)]
        public void StateClassConsoleWritelinePickupTest(int novac)
        {
            Client client = new Client(novac, "22", 25000);
            string expectedMessage = "Stanje na vasem racunu iznosi: "+ novac;
            stateClass.State(client);

            StringAssert.Contains(expectedMessage, stringWriter.ToString());
        }
    }
}
