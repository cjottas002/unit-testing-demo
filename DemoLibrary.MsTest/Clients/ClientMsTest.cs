using DemoLibrary.Clients;

namespace DemoLibrary.MsTest.Clients;

[TestClass]
public class ClientMsTest
{
    private Client _client = null!;

    [TestInitialize]
    public void Setup()
    {
        _client = new Client();
    }

    [TestMethod]
    public void CreateFullNameInputFirstAndLastNameReturnFullName()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        _client.CreateFullName("Jose", "Luis");

        // Assert
        Assert.AreEqual("Jose Luis", _client.ClientName);
        Assert.Contains("Luis", _client.ClientName);
        Assert.StartsWith("Jose", _client.ClientName);
        Assert.EndsWith("Luis", _client.ClientName);
    }

    [TestMethod]
    public void ClientNameNoValueReturnsNull()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        var clientName = _client.ClientName;

        // Assert
        Assert.IsNull(clientName);
    }

    [TestMethod]
    public void DiscountEvaluationDefaultClientReturnsDiscountInRange()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        var discount = _client.Discount;

        // Assert
        Assert.IsTrue(discount is >= 5 and <= 24,
            $"Discount {discount} is not in expected range [5, 24]");
    }

    [TestMethod]
    public void CreateFullNameInputFirstNameReturnsNotNull()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        _client.CreateFullName("Jose", "");

        // Assert
        Assert.IsNotNull(_client.ClientName);
        Assert.IsFalse(string.IsNullOrEmpty(_client.ClientName));
    }

    [TestMethod]
    public void ClientNameInputBlankNameThrowException()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        var exception = Assert.ThrowsExactly<ArgumentException>(() => _client.CreateFullName("", "Luis"));

        // Assert
        Assert.AreEqual("The name is blank", exception.Message);
    }

    [TestMethod]
    public void GetClientDetailCreateClientWithLessThan500OrderTotalReturnsBasicClient()
    {
        // Arrange
        _client.OrderTotal = 150;

        // Act
        var result = _client.GetClientDetail();

        // Assert
        Assert.IsInstanceOfType<BasicClient>(result);
    }

    [TestMethod]
    public void GetClientDetailCreateClientWithMoreThan500OrderTotalReturnsPremiumClient()
    {
        // Arrange
        _client.OrderTotal = 700;

        // Act
        var result = _client.GetClientDetail();

        // Assert
        Assert.IsInstanceOfType<PremiumClient>(result);
    }
}
