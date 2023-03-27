using System;
using DemoLibrary;
using Moq;

namespace DemoLibrary.NUnit
{
    public class ProductNUnitTest
    {
        [Test]
        public void GetPrice_PremiumClient_ReturnsPrice80()
        {
            var product = new Product()
            {
                Price = 50
            };

            var result = product.GetPrice(new Client { IsPremium = true });

            Assert.That(result, Is.EqualTo(40));
        }

        [Test]
        public void GetPrice_PremiumClientMoq_ReturnsPrice80()
        {
            var product = new Product()
            {
                Price = 50
            };

            var mocking = new Mock<IClient>();
            mocking.Setup(s => s.IsPremium).Returns(true);

            var result = product.GetPrice(mocking.Object);

            Assert.That(result, Is.EqualTo(40));
        }
    }
}
