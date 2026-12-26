using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnitTestingDemo.Library.Clients;
using UnitTestingDemo.Library.Products;
using Moq;

namespace UnitTestingDemo.NUnit.Products;

[TestFixture]
public class ProductServiceNUnitTest
{
    private Mock<IProductRepository> _repository = null!;
    private readonly Client _client = new() { IsPremium = true };
    private ProductService _service = null!;

    [SetUp]
    public void Setup()
    {
        _repository = new Mock<IProductRepository>();
        _service = new ProductService(_repository.Object);
    }

    [Test]
    public async Task GetPriceAsyncExistingProductReturnsPriceForClient()
    {
        // Arrange: ReturnsAsync prepara una tarea ya terminada con el producto.
        _repository.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new Product { Price = 50 });

        // Act: Se espera el resultado con await. La prueba devuelve Task para que el framework también la espere.
        var price = await _service.GetPriceAsync(1, _client, CancellationToken.None);

        // Assert: El cliente prémium paga el 80 % del precio.
        Assert.That(price, Is.EqualTo(40));
    }

    [Test]
    public async Task GetPriceAsyncUnknownProductThrows()
    {
        // Arrange: El repositorio no encuentra el producto.
        _repository.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        // Act: La excepción llega al esperar la tarea. Sin el await de la aserción, la prueba pasaría aunque no se lanzara.
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetPriceAsync(1, _client, CancellationToken.None));

        // Assert: El mensaje identifica el producto.
        Assert.That(exception?.Message, Is.EqualTo("The product 1 does not exist"));
    }

    [Test]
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
        await Assert.CatchAsync<OperationCanceledException>(() => pendingPrice);
    }
}
