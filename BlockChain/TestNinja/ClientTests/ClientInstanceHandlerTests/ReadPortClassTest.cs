using ClientNS.InstanceHandlerClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests.ClientInstanceHandlerTests
{
    internal class ReadPortClassTest
    {
        private string data;
        private string filePath;
        private static readonly UpdatePortClass upc = new UpdatePortClass();
        private static readonly ReadPortClass readPortClass = new ReadPortClass();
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
        [TestCase("25000")]
        [TestCase("25001")]
        [TestCase("25002")]
        [TestCase("25003")]
        [TestCase("25004")]
        [TestCase("25005")]
        public void ReadPortClassEqualTest(string Data)
        {
            data = Data;
            filePath = "../../../../InstanceLog.txt";
            upc.UpdatePort(data, filePath);
            int port = int.Parse(data);

            Assert.AreEqual(port, ReadPortClass.ReadPort(filePath, upc));
        }
    }
}
