using System;
using DemoLibrary.Clients;

namespace DemoLibrary.NUnit.Clients;

[TestFixture]
public class ClientNUnitTest
{
    private Client _client;

    [SetUp]
    public void Setup()
    {
        _client = new Client();
    }

    [Test]
    public void CreateFullNameInputFirstAndLastNameReturnFullName()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        _client.CreateFullName("Jose", "Luis");

        // Assert
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(_client.ClientName, Is.EqualTo("Jose Luis"));
        Assert.That(_client.ClientName, Does.Contain("Luis"));
        Assert.That(_client.ClientName, Does.Contain("luis").IgnoreCase);
        Assert.That(_client.ClientName, Does.StartWith("Jose"));
        Assert.That(_client.ClientName, Does.EndWith("Luis"));
    }

    [Test]
    public void ClientNameNoValueReturnsNull()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        var clientName = _client.ClientName;

        // Assert
        Assert.That(clientName, Is.Null);
    }

    [Test]
    public void DiscountEvaluationDefaultClientReturnsDiscountInRange()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        var discount = _client.Discount;

        // Assert
        Assert.That(discount, Is.InRange(5, 24));
    }

    [Test]
    public void CreateFullNameInputFirstNameReturnsNotNull()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        _client.CreateFullName("Jose", "");

        // Assert
        Assert.That(_client.ClientName, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    public void ClientNameInputBlankNameThrowException()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act: La llamada se ejecuta al evaluar la aserción.
        Action createFullName = () => _client.CreateFullName("", "Luis");

        // Assert
        Assert.That(createFullName, Throws.ArgumentException.With.Message.EqualTo("The name is blank"));
    }

    [Test]
    public void GetClientDetailCreateClientWithLessThan500OrderTotalReturnsBasicClient()
    {
        // Arrange
        _client.OrderTotal = 150;

        // Act
        var result = _client.GetClientDetail();

        // Assert
        Assert.That(result, Is.TypeOf<BasicClient>());
    }

    [Test]
    public void GetClientDetailCreateClientWithMoreThan500OrderTotalReturnsPremiumClient()
    {
        // Arrange
        _client.OrderTotal = 700;

        // Act
        var result = _client.GetClientDetail();

        // Assert
        Assert.That(result, Is.TypeOf<PremiumClient>());
    }
}
