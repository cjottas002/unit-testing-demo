using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnitTestingDemo.Library.Clients;

namespace UnitTestingDemo.Library.Products;

public class ProductService(IProductRepository repository)
{
    public async Task<decimal> GetPriceAsync(int productId, IClient client, CancellationToken cancellationToken = default)
    {
        var product = await repository.FindAsync(productId, cancellationToken)
                      ?? throw new KeyNotFoundException($"The product {productId} does not exist");

        return product.GetPrice(client);
    }
}
