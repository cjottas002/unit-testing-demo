using System;
using DemoLibrary;

namespace DemoLibrary.MSTest
{
    [TestClass]
    public class ClientMSTest
    {
        private Client client = null!;

        [TestInitialize]
        public void Setup()
        {
            client = new Client();
        }

        [TestMethod]
        public void CreateFullName_InputFirstAndLastName_ReturnFullName()
        {
            client.CreateFullName("Jose", "Luis");

            Assert.AreEqual("Jose Luis", client.ClientName);
            StringAssert.Contains(client.ClientName, "Luis");
            StringAssert.StartsWith(client.ClientName, "Jose");
            StringAssert.EndsWith(client.ClientName, "Luis");
        }

        [TestMethod]
        public void ClientName_NoValue_ReturnsNull()
        {
            Assert.IsNull(client.ClientName);
        }

        [TestMethod]
        public void DiscountEvaluation_DefaultClient_ReturnsDiscountInRange()
        {
            int discount = client.Discount;

            Assert.IsTrue(discount >= 5 && discount <= 24,
                $"Discount {discount} is not in expected range [5, 24]");
        }

        [TestMethod]
        public void CreateFullName_InputFirstName_ReturnsNotNull()
        {
            client.CreateFullName("Jose", "");

            Assert.IsNotNull(client.ClientName);
            Assert.IsFalse(string.IsNullOrEmpty(client.ClientName));
        }

        [TestMethod]
        public void ClientName_InputBlankName_ThrowException()
        {
            var exception = Assert.ThrowsExactly<ArgumentException>(() => client.CreateFullName("", "Luis"));

            Assert.AreEqual("The name is blank", exception.Message);
        }

        [TestMethod]
        public void GetClientDetail_CreateClientWithLessThan500OrderTotal_ReturnsBasicClient()
        {
            client.OrderTotal = 150;

            var result = client.GetClientDetail();

            Assert.IsInstanceOfType(result, typeof(BasicClient));
        }

        [TestMethod]
        public void GetClientDetail_CreateClientWithMoreThan500OrderTotal_ReturnsPremiumClient()
        {
            client.OrderTotal = 700;

            var result = client.GetClientDetail();

            Assert.IsInstanceOfType(result, typeof(PremiumClient));
        }
    }
}
