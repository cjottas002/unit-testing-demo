using UnitTestingDemo.Library.Clients;

namespace UnitTestingDemo.Library.Products;

public class Product
{
    public decimal Price { get; init; }

    public decimal GetPrice(IClient client)
    {
        if (!client.IsPremium)
        {
            return Price;
        }

        return Price * .8m;
    }
}
