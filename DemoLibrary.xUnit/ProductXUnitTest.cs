using System;
using DemoLibrary;
using Moq;
using Xunit;

namespace DemoLibrary.xUnit
{
    public class ProductXUnitTest
    {
        [Fact]
        public void GetPrice_PremiumClient_ReturnsPrice80()
        {
            var product = new Product()
            {
                Price = 50
            };

            var result = product.GetPrice(new Client { IsPremium = true });

            Assert.Equal(40, result);
        }

        [Fact]
        public void GetPrice_PremiumClientMoq_ReturnsPrice80()
        {
            var product = new Product()
            {
                Price = 50
            };

            var mocking = new Mock<IClient>();
            mocking.Setup(s => s.IsPremium).Returns(true);

            var result = product.GetPrice(mocking.Object);

            Assert.Equal(40, result);
        }
    }
}
