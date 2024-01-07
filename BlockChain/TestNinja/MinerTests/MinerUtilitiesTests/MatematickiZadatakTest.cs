using MinerNS.MinerClasses.Utilities;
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
            MatematickiZadatakClass matematickiZadatakClass = new MatematickiZadatakClass();
            string retVal = MatematickiZadatakClass.MatematickiZadatak(hash);
            //string prvaTri = retVal[0] + retVal[1] + retVal[2];
            string prvaTri = "";
            for(int i = 0; i < 3; i++)
            {
                prvaTri += retVal[i];
            }
            StringAssert.Contains("000", prvaTri);
            
        }
    }
}
