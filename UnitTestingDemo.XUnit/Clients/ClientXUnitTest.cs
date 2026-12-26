using UnitTestingDemo.Library.Clients;

namespace UnitTestingDemo.XUnit.Clients;

public class ClientXUnitTest
{
    private readonly Client _client = new();

    [Fact]
    public void CreateFullNameInputFirstAndLastNameReturnFullName()
    {
        // Arrange: Se parte de un cliente nuevo, preparado por la inicialización de la prueba.

        // Act: Se forma el nombre completo con nombre y apellido.
        _client.CreateFullName("Jose", "Luis");

        // Assert: Se comprueba el texto guardado y la posición de cada parte del nombre.
        Assert.Equal("Jose Luis", _client.ClientName);
        Assert.Contains("Luis", _client.ClientName);
        Assert.StartsWith("Jose", _client.ClientName);
        Assert.EndsWith("Luis", _client.ClientName);
    }

    [Fact]
    public void ClientNameNoValueReturnsNull()
    {
        // Arrange: El cliente recién creado todavía no tiene un nombre asignado.

        // Act: Se consulta el nombre antes de rellenarlo.
        var clientName = _client.ClientName;

        // Assert: La propiedad debe reflejar la ausencia de nombre con null.
        Assert.Null(clientName);
    }

    [Fact]
    public void DiscountEvaluationDefaultClientReturnsDiscountInRange()
    {
        // Arrange: Se usa un cliente nuevo con su configuración de descuento inicial.

        // Act: Se consulta el descuento antes de modificar el cliente.
        var discount = _client.Discount;

        // Assert: Se verifica que el descuento inicial pertenece al intervalo de 5 a 24.
        Assert.InRange(discount, 5, 24);
    }

    [Fact]
    public void CreateFullNameInputFirstNameReturnsNameWithoutTrailingSpace()
    {
        // Arrange: Se parte de un cliente nuevo y se omite el apellido para probar ese caso.

        // Act: Se forma el nombre con un nombre de pila válido y un apellido vacío.
        _client.CreateFullName("Jose", "");

        // Assert: El nombre de pila se guarda tal cual, sin el espacio que lo separaría del apellido.
        Assert.Equal("Jose", _client.ClientName);
    }

    [Fact]
    public void ClientNameInputBlankNameThrowException()
    {
        // Arrange: Se prepara un cliente y una entrada con el nombre vacío aunque haya apellido.

        // Act: Se intenta formar el nombre completo con esa entrada.
        var exceptionDetail = Assert.Throws<ArgumentException>(() => _client.CreateFullName("", "Luis"));

        // Assert: El nombre vacío se rechaza con ArgumentException y con el mensaje esperado.
        Assert.Equal("The name is blank", exceptionDetail.Message);
    }

    [Theory]
    [InlineData(150)]
    [InlineData(499)]
    public void GetClientDetailCreateClientWithLessThan500OrderTotalReturnsBasicClient(int orderTotal)
    {
        // Arrange: Se asigna un total por debajo de 500, incluido el último valor antes del umbral.
        _client.OrderTotal = orderTotal;

        // Act: Se solicita la categoría que corresponde al total.
        var result = _client.GetClientDetail();

        // Assert: El cliente se clasifica como básico.
        Assert.IsType<BasicClient>(result);
    }

    [Theory]
    [InlineData(500)]
    [InlineData(700)]
    public void GetClientDetailCreateClientWith500OrMoreOrderTotalReturnsPremiumClient(int orderTotal)
    {
        // Arrange: Se asigna un total que alcanza o supera el umbral de 500.
        _client.OrderTotal = orderTotal;

        // Act: Se solicita la categoría que corresponde al total.
        var result = _client.GetClientDetail();

        // Assert: El cliente se clasifica como prémium.
        Assert.IsType<PremiumClient>(result);
    }

    [Fact]
    public void CreateFullNameSetsDiscountTo30()
    {
        // Arrange: Se parte de un cliente nuevo, con el descuento inicial de 10.

        // Act: Se forma el nombre completo, que también actualiza el descuento.
        _client.CreateFullName("Jose", "Luis");

        // Assert: El descuento pasa a ser 30.
        Assert.Equal(30, _client.Discount);
    }
}
