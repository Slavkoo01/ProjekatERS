using SmartContractNS.SmartContractClasses;

namespace TestNinja
{
    public class Tests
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
            Assert.Pass();
        }
        /*
        [SetUp]     
        public void Setup()
        {
        }
        */
    }
}