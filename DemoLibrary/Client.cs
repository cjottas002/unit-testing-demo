using System;
namespace DemoLibrary
{

    public interface IClient
    {
        string ClientName { get; set; }
        int Discount { get; set; }
        int OrderTotal { get; set; }
        bool IsPremium { get; set; }

        string CreateFullName(string firstName, string lastName);
        ClientType GetClientDetail();
    }

    public class Client
    {

        public string ClientName { get; set; }

        public int Discount { get; set; }

        public int OrderTotal { get; set; }

        public bool IsPremium { get; set; }

        public Client()
        {
            IsPremium = false;
            Discount = 10;
        }

        public string CreateFullName(string firstName, string lastName)
        {

            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException("The name is blank");
            }

            Discount = 30;
            ClientName = $"{firstName} {lastName}";
            return ClientName;
        }

        public ClientType GetClientDetail()
        {
            if (OrderTotal < 500)
            {
                return new BasicClient();
            }

            return new PremiumClient();
        }
    }

    public class ClientType { }
    public class BasicClient : ClientType { }
    public class PremiumClient : ClientType { }
}
