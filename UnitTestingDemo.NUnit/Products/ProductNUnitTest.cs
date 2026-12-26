using UnitTestingDemo.Library.Clients;
using UnitTestingDemo.Library.Products;
using Moq;

namespace UnitTestingDemo.NUnit.Products;

[TestFixture]
public class ProductNUnitTest
{
    [Test]
    public void GetPricePremiumClientReturnsPrice80()
    {
        // Arrange: Se prepara un producto de precio 50 y un cliente prémium real.
        var product = new Product
        {
            Price = 50
        };

        // Act: Se calcula el precio aplicable a ese cliente.
        var result = product.GetPrice(new Client { IsPremium = true });

        // Assert: El precio final es 40, el 80 % del original.
        Assert.That(result, Is.EqualTo(40));
    }

    [Test]
    public void GetPricePremiumClientMoqReturnsPrice80()
    {
        // Arrange: Se prepara un producto de precio 50 y un mock de IClient que indica que el cliente es prémium.
        var product = new Product
        {
            Price = 50
        };

        var mocking = new Mock<IClient>();
        mocking.Setup(s => s.IsPremium).Returns(true);

        // Act: Se calcula el precio a través del contrato IClient.
        var result = product.GetPrice(mocking.Object);

        // Assert: El descuento se aplica con los datos del contrato y deja el precio en 40.
        Assert.That(result, Is.EqualTo(40));
    }

    [Test]
    public void GetPriceNonPremiumClientReturnsFullPrice()
    {
        // Arrange: Se prepara un producto de precio 50 y un cliente que no es prémium.
        var product = new Product
        {
            Price = 50
        };

        // Act: Se calcula el precio aplicable a ese cliente.
        var result = product.GetPrice(new Client { IsPremium = false });

        // Assert: El precio no recibe descuento.
        Assert.That(result, Is.EqualTo(50));
    }
}
