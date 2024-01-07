using ClientNS.InstanceHandler;
using ClientNS.InstanceHandlerClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestNinja.ClientTests.ClientInstanceHandlerTests
{
    internal class InstanceHandlerClientTest
    {
        [SetUp]
        public void Setup()
        {
            // Redirect console output to StringWriter
            Console.SetOut(new StringWriter());
            Console.SetError(new StringWriter());
        }

        [TearDown]
        public void TearDown()
        {
            // Reset console output to default
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
            Console.SetError(new StreamWriter(Console.OpenStandardError()));
        }

        [Test]
        public void InstanceHandlerClientexceptionTest()
        {

            Assert.DoesNotThrow(() => InstanceHandlerClient.ReadClientPort());
        }
    }
}
