using DemoLibrary.Clients;
using DemoLibrary.Products;
using Moq;

namespace DemoLibrary.MsTest.Products;

[TestClass]
public class ProductMsTest
{
    [TestMethod]
    public void GetPricePremiumClientReturnsPrice80()
    {
        // Arrange
        var product = new Product
        {
            Price = 50
        };

        // Act
        var result = product.GetPrice(new Client { IsPremium = true });

        // Assert
        Assert.AreEqual(40, result);
    }

    [TestMethod]
    public void GetPricePremiumClientMoqReturnsPrice80()
    {
        // Arrange
        var product = new Product
        {
            Price = 50
        };

        var mocking = new Mock<IClient>();
        mocking.Setup(s => s.IsPremium).Returns(true);

        // Act
        var result = product.GetPrice(mocking.Object);

        // Assert
        Assert.AreEqual(40, result);
    }
}
