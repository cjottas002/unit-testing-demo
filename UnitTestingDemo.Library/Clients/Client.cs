using System;

namespace UnitTestingDemo.Library.Clients;

public class Client : IClient
{
    public string? ClientName { get; private set; }

    public int Discount { get; private set; } = 10;

    public int OrderTotal { get; set; }

    public bool IsPremium { get; init; }

    public string CreateFullName(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("The name is blank");
        }

        Discount = 30;
        ClientName = $"{firstName} {lastName}".Trim();
        return ClientName;
    }

    public ClientType GetClientDetail()
    {
        if (OrderTotal < 500)
            return new BasicClient();

        return new PremiumClient();
    }
}
