using System;
using DemoLibrary;
using Moq;

namespace DemoLibrary.MSTest
{
    [TestClass]
    public class ProductMSTest
    {
        [TestMethod]
        public void GetPrice_PremiumClient_ReturnsPrice80()
        {
            var product = new Product()
            {
                Price = 50
            };

            var result = product.GetPrice(new Client { IsPremium = true });

            Assert.AreEqual(40, result);
        }

        [TestMethod]
        public void GetPrice_PremiumClientMoq_ReturnsPrice80()
        {
            var product = new Product()
            {
                Price = 50
            };

            var mocking = new Mock<IClient>();
            mocking.Setup(s => s.IsPremium).Returns(true);

            var result = product.GetPrice(mocking.Object);

            Assert.AreEqual(40, result);
        }
    }
}
