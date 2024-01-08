using MinerNS.MinerClasses.Utilities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests.MinerUtilitiesTests
{
    internal class MatematickiZadatakTest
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
        [TestCase("bilo sta")]
        [TestCase("null")]
        [TestCase("tom brady superbowl")]
        [TestCase("bice nula na jendom od prva tri mesta")]
        [TestCase("vec je dosla nula")]
        [TestCase("evo je i druga")]
        [TestCase("cak mozda i treca")]
        public void MatZadTest(string hash)
        {
            var mockRandom = new Mock<Random>();
            mockRandom.SetupSequence(r => r.Next(It.IsAny<int>(), It.IsAny<int>()))
                      .Returns(1)
                      .Returns(2)
                      .Returns(3)
                      .Returns(4);

            var matematickiZadatakClass = new MatematickiZadatakClass(mockRandom.Object);

            hash += matematickiZadatakClass.ToString();
            
            string retVal = MatematickiZadatakClass.MatematickiZadatak(hash);

            Assert.That(retVal, Does.Match("^000"));

        }
    }
}
