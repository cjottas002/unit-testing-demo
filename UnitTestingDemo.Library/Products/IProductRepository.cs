using System.Threading;
using System.Threading.Tasks;

namespace UnitTestingDemo.Library.Products;

public interface IProductRepository
{
    /// <summary>Devuelve null si el producto no existe.</summary>
    Task<Product?> FindAsync(int productId, CancellationToken cancellationToken);
}
