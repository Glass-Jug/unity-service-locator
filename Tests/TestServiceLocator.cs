using NUnit.Framework;

namespace GlassJug.ServiceLocator.Tests
{
    public class TestServiceLocator
    {
        [TearDown]
        public void TearDown()
        {
            ServiceLocator.UnregisterAllServices();
        }
    
        // A Test behaves as an ordinary method
        [Test]
        [TestCase(699)]
        [TestCase(1000)]
        [TestCase(300)]
        [TestCase(125)]
        public void Test_ServiceRegisteredAndGot(int value)
        {
            var service = new MockService(value);
            ServiceLocator.RegisterService(service);
        
            var gotService = ServiceLocator.GetService<MockService>();
            Assert.AreEqual(value, gotService.MockVariable);
            Assert.AreEqual(service.MockVariable, gotService.MockVariable);
            Assert.AreEqual(service, gotService);
        }
    }
}
