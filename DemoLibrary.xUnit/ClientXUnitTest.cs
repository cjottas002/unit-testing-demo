using System;
using DemoLibrary;
using Xunit;

namespace DemoLibrary.xUnit
{

    public class ClientXUnitTest
    {
        private Client client;

        public ClientXUnitTest()
        {
            client = new Client();
        }

        [Fact]
        public void CreateFullName_InputFirstAndLastName_ReturnFullName()
        {
            // act
            client.CreateFullName("Jose", "Luis");

            // asserts
            Assert.Equal("Jose Luis", client.ClientName);
            Assert.Contains("Luis", client.ClientName);
            Assert.StartsWith("Jose", client.ClientName);
            Assert.EndsWith("Luis", client.ClientName);
        }

        [Fact]
        public void ClientName_NoValue_ReturnsNull()
        {
            Assert.Null(client.ClientName);
        }

        [Fact]
        public void DiscountEvaluation_DefaultClient_ReturnsDiscountInRange()
        {
            int discount = client.Discount;
            Assert.InRange(discount, 5, 24);
        }

        [Fact]
        public void CreateFullName_InputFirstName_ReturnsNotNull()
        {
            client.CreateFullName("Jose", "");
            Assert.NotNull(client.ClientName);
            Assert.False(string.IsNullOrEmpty(client.ClientName));
        }

        [Fact]
        public void ClientName_InputBlankName_ThrowException()
        {
            var exceptionDetail = Assert.Throws<ArgumentException>(() => client.CreateFullName("", "Luis"));
            Assert.Equal("The name is blank", exceptionDetail.Message);

            Assert.Throws<ArgumentException>(() => client.CreateFullName("", "Luis"));
        }

        [Fact]
        public void GetClientDetail_CreateClientWithLessThan500OrderTotal_ReturnsBasicClient()
        {
            client.OrderTotal = 150;
            var result = client.GetClientDetail();
            Assert.IsType<BasicClient>(result);
        }

        [Fact]
        public void GetClientDetail_CreateClientWithMoreThan500OrderTotal_ReturnsPremiumClient()
        {
            client.OrderTotal = 700;
            var result = client.GetClientDetail();
            Assert.IsType<PremiumClient>(result);
        }
    }
}
