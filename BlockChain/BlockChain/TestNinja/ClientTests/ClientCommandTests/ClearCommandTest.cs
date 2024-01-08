using ClientNS.ClientClasses;
using ClientNS.ClientClasses.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestNinja.ClientTests.ClientCommandTests
{
    public class ClearCommandTest
    {
        private static readonly ClearCommand clearCommand = new ClearCommand();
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
        [TestCase(243, "tom", 25000)]
        [TestCase(2, "mike", 25001)]
        [TestCase(5555, "evans", 25002)]
        [TestCase(1212, "rodgers", 25003)]
        [TestCase(90, "shark", 25004)]
        public void ClearCommandTestIsConsoleClear(int novac, string id, int port)
        {
            Client client = new Client(novac, id, port);

            clearCommand.Execute(client);
            string expectedValue = "Konzola je presumerena zbog unit testa";
            string actualValue = stringWriter.ToString();
            StringAssert.Contains(expectedValue, actualValue);  

        }
    }
}
