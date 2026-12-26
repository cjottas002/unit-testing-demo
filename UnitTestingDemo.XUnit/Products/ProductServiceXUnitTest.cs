using UnitTestingDemo.Library.Clients;
using UnitTestingDemo.Library.Products;
using Moq;

namespace UnitTestingDemo.XUnit.Products;

public class ProductServiceXUnitTest
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly Client _client = new() { IsPremium = true };
    private readonly ProductService _service;

    public ProductServiceXUnitTest()
    {
        _service = new ProductService(_repository.Object);
    }

    [Fact]
    public async Task GetPriceAsyncExistingProductReturnsPriceForClient()
    {
        // Arrange: ReturnsAsync prepara una tarea ya terminada con el producto.
        _repository.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new Product { Price = 50 });

        // Act: Se espera el resultado con await. La prueba devuelve Task para que el framework también la espere.
        var price = await _service.GetPriceAsync(1, _client, TestContext.Current.CancellationToken);

        // Assert: El cliente prémium paga el 80 % del precio.
        Assert.Equal(40, price);
    }

    [Fact]
    public async Task GetPriceAsyncUnknownProductThrows()
    {
        // Arrange: El repositorio no encuentra el producto.
        _repository.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        // Act: La excepción llega al esperar la tarea. Sin el await de la aserción, la prueba pasaría aunque no se lanzara.
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetPriceAsync(1, _client, TestContext.Current.CancellationToken));

        // Assert: El mensaje identifica el producto.
        Assert.Equal("The product 1 does not exist", exception.Message);
    }

    [Fact]
    public async Task GetPriceAsyncCanceledStopsWaiting()
    {
        // Arrange: La búsqueda no termina nunca, salvo que se cancele.
        using var cancellation = new CancellationTokenSource();
        _repository
            .Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>()))
            .Returns(async (int _, CancellationToken token) =>
            {
                await Task.Delay(Timeout.Infinite, token);
                return null;
            });

        // Act: Se pide el precio y se cancela mientras espera.
        var pendingPrice = _service.GetPriceAsync(1, _client, cancellation.Token);
        await cancellation.CancelAsync();

        // Assert: La cancelación llega hasta el repositorio y termina la operación.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pendingPrice);
    }
}
