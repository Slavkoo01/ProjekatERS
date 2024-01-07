using SmartContractNS.InstancesHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.InstanceHandlerTests
{
    internal class InstanceHandlerTest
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
        [TestCase("neki string koji ne sadrzi frontslash")]
        [TestCase("tom brady")]
        [TestCase("ovo je backslash \\")]
        [TestCase("51234123")]
        [TestCase("51 $$$ ##@#%")]
        public void Test1(string filePath)
        {
            InstanceHandler instanceHanlder = new InstanceHandler();
            InstanceHandler.WritingIntoAFile(filePath);
            string expectedMessage = "File path is invalid, it doesn't contain frontslash character";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }
    }
}
