using UnitTestingDemo.Library.Clients;

namespace UnitTestingDemo.MsTest.Clients;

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
        // Arrange: Se parte de un cliente nuevo, preparado por la inicialización de la prueba.

        // Act: Se forma el nombre completo con nombre y apellido.
        _client.CreateFullName("Jose", "Luis");

        // Assert: Se comprueba el texto guardado y la posición de cada parte del nombre.
        Assert.IsNotNull(_client.ClientName);
        Assert.AreEqual("Jose Luis", _client.ClientName);
        Assert.Contains("Luis", _client.ClientName);
        Assert.StartsWith("Jose", _client.ClientName);
        Assert.EndsWith("Luis", _client.ClientName);
    }

    [TestMethod]
    public void ClientNameNoValueReturnsNull()
    {
        // Arrange: El cliente recién creado todavía no tiene un nombre asignado.

        // Act: Se consulta el nombre antes de rellenarlo.
        var clientName = _client.ClientName;

        // Assert: La propiedad debe reflejar la ausencia de nombre con null.
        Assert.IsNull(clientName);
    }

    [TestMethod]
    public void DiscountEvaluationDefaultClientReturnsDiscountInRange()
    {
        // Arrange: Se usa un cliente nuevo con su configuración de descuento inicial.

        // Act: Se consulta el descuento antes de modificar el cliente.
        var discount = _client.Discount;

        // Assert: Se verifica que el descuento inicial pertenece al intervalo de 5 a 24.
        Assert.IsTrue(discount is >= 5 and <= 24,
            $"Discount {discount} is not in expected range [5, 24]");
    }

    [TestMethod]
    public void CreateFullNameInputFirstNameReturnsNameWithoutTrailingSpace()
    {
        // Arrange: Se parte de un cliente nuevo y se omite el apellido para probar ese caso.

        // Act: Se forma el nombre con un nombre de pila válido y un apellido vacío.
        _client.CreateFullName("Jose", "");

        // Assert: El nombre de pila se guarda tal cual, sin el espacio que lo separaría del apellido.
        Assert.AreEqual("Jose", _client.ClientName);
    }

    [TestMethod]
    public void ClientNameInputBlankNameThrowException()
    {
        // Arrange: Se prepara un cliente y una entrada con el nombre vacío aunque haya apellido.

        // Act: Se intenta formar el nombre completo con esa entrada.
        var exception = Assert.ThrowsExactly<ArgumentException>(() => _client.CreateFullName("", "Luis"));

        // Assert: El nombre vacío se rechaza con ArgumentException y con el mensaje esperado.
        Assert.AreEqual("The name is blank", exception.Message);
    }

    [TestMethod]
    [DataRow(150)]
    [DataRow(499)]
    public void GetClientDetailCreateClientWithLessThan500OrderTotalReturnsBasicClient(int orderTotal)
    {
        // Arrange: Se asigna un total por debajo de 500, incluido el último valor antes del umbral.
        _client.OrderTotal = orderTotal;

        // Act: Se solicita la categoría que corresponde al total.
        var result = _client.GetClientDetail();

        // Assert: El cliente se clasifica como básico.
        Assert.IsInstanceOfType<BasicClient>(result);
    }

    [TestMethod]
    [DataRow(500)]
    [DataRow(700)]
    public void GetClientDetailCreateClientWith500OrMoreOrderTotalReturnsPremiumClient(int orderTotal)
    {
        // Arrange: Se asigna un total que alcanza o supera el umbral de 500.
        _client.OrderTotal = orderTotal;

        // Act: Se solicita la categoría que corresponde al total.
        var result = _client.GetClientDetail();

        // Assert: El cliente se clasifica como prémium.
        Assert.IsInstanceOfType<PremiumClient>(result);
    }

    [TestMethod]
    public void CreateFullNameSetsDiscountTo30()
    {
        // Arrange: Se parte de un cliente nuevo, con el descuento inicial de 10.

        // Act: Se forma el nombre completo, que también actualiza el descuento.
        _client.CreateFullName("Jose", "Luis");

        // Assert: El descuento pasa a ser 30.
        Assert.AreEqual(30, _client.Discount);
    }
}
