using DemoLibrary.Clients;
using DemoLibrary.Products;
using Moq;
using Xunit;

namespace DemoLibrary.xUnit.Products;

public class ProductXUnitTest
{
    [Fact]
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
        Assert.Equal(40, result);
    }

    [Fact]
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
        Assert.Equal(40, result);
    }
}
