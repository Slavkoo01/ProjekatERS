using ClientNS.ClientClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNinja.ClientTests
{
    internal class SocketAndEndPointTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void SocketAndEndPointConstructorWithoutParametersTest()
        {
            SocketAndEndPoint socketAndEndPoint = new SocketAndEndPoint();

            // Assert
            Assert.IsNull(socketAndEndPoint.sock);
            Assert.IsNull(socketAndEndPoint.ep);

        }

    }
}
