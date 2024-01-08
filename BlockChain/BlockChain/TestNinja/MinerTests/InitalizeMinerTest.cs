using MinerNS.MinerClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.MinerTests
{
    internal class InitalizeMinerTest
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
        [TestCase("tom", 70001)]
        [TestCase("a", 70042)]
        [TestCase("dwarf", 100000)]
        [TestCase("pickaxe", 800000)]
        [TestCase("shovel", 80000)]
        public void InitMiner(string id, int port)
        {
            Miner miner = new Miner(id, port);
            miner.InitializeMiner();
            string expectedMessage = "Preveliki port za minera, ne sme da bude preko 70000";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }
        [Test]
        [TestCase("tom", 25007)]
        [TestCase("thomas", 25008)]
        [TestCase("t523423m", 25009)]
        [TestCase("$$$$", 25010)]
        public void StartMessageLoopMinerTest(string id, int port)
        {
            Miner miner = new Miner(id, port);
            miner.StartMessageLoop();
            string expectedMessage = "Socket ili end point su null";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }

        [Test]
        [TestCase("t___om", 25007)]
        [TestCase("tom", 25008)]
        [TestCase("t%@#%```++m+", 25009)]
        [TestCase("m", 25010)]
        public async Task InitialMessageAsync(string id, int port)
        {
            Miner miner = new Miner(id, port);
            await miner.InitialMessage();
            string expectedMessage = "";    //ocekujemo da prodje sve kako treba sa validnim podacima
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }
        [Test]
        [TestCase("nesto ista")]
        [TestCase("nesto sto nebi trebalo")]
        [TestCase("nesto nezamislivo")]
        [TestCase("shadow realm")]
        [TestCase("trcanje na prazan stomak")]
        [TestCase("fasted cardio")]
        public void MinerCommandTest(string userInput)
        {
            Miner miner = new Miner("edward", 25007);
            miner.Command(userInput);
            string expectedMessage = "Invalid command. Please try again.";
            string actualMessage = stringWriter.ToString();
            StringAssert.Contains(expectedMessage, actualMessage);
        }

    }
}
