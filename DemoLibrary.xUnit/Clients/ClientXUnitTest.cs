using DemoLibrary.Clients;
using Xunit;

namespace DemoLibrary.xUnit.Clients;

public class ClientXUnitTest
{
    private readonly Client _client = new();

    [Fact]
    public void CreateFullNameInputFirstAndLastNameReturnFullName()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        _client.CreateFullName("Jose", "Luis");

        // Assert
        Assert.Equal("Jose Luis", _client.ClientName);
        Assert.Contains("Luis", _client.ClientName);
        Assert.StartsWith("Jose", _client.ClientName);
        Assert.EndsWith("Luis", _client.ClientName);
    }

    [Fact]
    public void ClientNameNoValueReturnsNull()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        var clientName = _client.ClientName;

        // Assert
        Assert.Null(clientName);
    }

    [Fact]
    public void DiscountEvaluationDefaultClientReturnsDiscountInRange()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        var discount = _client.Discount;

        // Assert
        Assert.InRange(discount, 5, 24);
    }

    [Fact]
    public void CreateFullNameInputFirstNameReturnsNotNull()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        _client.CreateFullName("Jose", "");

        // Assert
        Assert.NotNull(_client.ClientName);
        Assert.False(string.IsNullOrEmpty(_client.ClientName));
    }

    [Fact]
    public void ClientNameInputBlankNameThrowException()
    {
        // Arrange: Se usa el cliente inicializado por la prueba.

        // Act
        var exceptionDetail = Assert.Throws<ArgumentException>(() => _client.CreateFullName("", "Luis"));

        // Assert
        Assert.Equal("The name is blank", exceptionDetail.Message);
    }

    [Fact]
    public void GetClientDetailCreateClientWithLessThan500OrderTotalReturnsBasicClient()
    {
        // Arrange
        _client.OrderTotal = 150;

        // Act
        var result = _client.GetClientDetail();

        // Assert
        Assert.IsType<BasicClient>(result);
    }

    [Fact]
    public void GetClientDetailCreateClientWithMoreThan500OrderTotalReturnsPremiumClient()
    {
        // Arrange
        _client.OrderTotal = 700;

        // Act
        var result = _client.GetClientDetail();

        // Assert
        Assert.IsType<PremiumClient>(result);
    }
}
