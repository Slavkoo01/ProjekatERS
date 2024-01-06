namespace TestNinja
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            Console.SetOut(new StringWriter());
            Console.SetError(new StringWriter());
        }
        [TearDown]
        public void TearDown()
        {
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
            Console.SetError(new StreamWriter(Console.OpenStandardError()));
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