using ClientNS.InstanceHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ClientNS.InstanceHandlerClient;

namespace TestNinja.ClientTests.ClientInstanceHandlerTests
{
    internal class UpdatePortClassTest
    {
        private string data;
        private string filePath;
        private static readonly UpdatePortClass upc = new UpdatePortClass();

        [SetUp]     //ovde set up-ujemo nase podatke, ovde se inicijalizuju objekti
        public void Setup()
        {
        }

        [Test]
        [TestCase("25000")]
        [TestCase("25001")]
        [TestCase("25002")]
        [TestCase("25003")]
        [TestCase("25004")]
        [TestCase("25005")]
        public void UpdatePortClassExceptionTest(string port)
        {
            data = port;
            filePath = "../../../../InstanceLog.txt";

            Assert.DoesNotThrow(() => upc.UpdatePort(data, filePath));
            //Assert.Throws<ObjectDisposedException>(() => upc.UpdatePort(data, filePath));

        }
    }
}
