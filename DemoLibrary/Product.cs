using System;
namespace DemoLibrary
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public double Price { get; set; }

        public double GetPrice(Client client)
        {
            if (client.IsPremium)
            {
                return Price * .8;
            }

            return Price;
        }

        public double GetPrice(IClient client)
        {
            if (client.IsPremium)
            {
                return Price * .8;
            }

            return Price;
        }

    }
}
