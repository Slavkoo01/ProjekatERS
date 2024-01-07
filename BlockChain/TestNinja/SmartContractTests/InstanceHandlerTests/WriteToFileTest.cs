using Moq;
using SmartContractNS.InstancesHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.SmartContractTests.InstanceHandlerTests
{
    internal class WriteToFileTest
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
        [TestCase("fneoajoisdjfa")]
        [TestCase("12342135231")]
        [TestCase("mora da ima front slash")]
        [TestCase("ne moze da nema %@#$ from %$@% slash")]
        [TestCase("\\\\\\ovo sve u back slashevi")]
        public void WriteToFileTesting(string filePath)
        {
            WriteToFileClass writeToFileClass = new WriteToFileClass();
            WriteToFileClass.WriteToFile(filePath);
            string expectedValue = "File path is invalid, it doesn't contain frontslash character";
            string actualValue = stringWriter.ToString();   
            StringAssert.Contains(expectedValue, actualValue);
        }
    }
}
