using UnitTestingDemo.Library.Clients;

namespace UnitTestingDemo.Library.Products;

public class Product
{
    public double Price { get; init; }

    public double GetPrice(Client client)
    {
        return GetPriceFor(client.IsPremium);
    }

    public double GetPrice(IClient client)
    {
        return GetPriceFor(client.IsPremium);
    }

    private double GetPriceFor(bool isPremium)
    {
        if (!isPremium)
        {
            return Price;
        }

        return Price * .8;
    }
}
