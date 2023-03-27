using System;
using DemoLibrary;

namespace DemoLibrary.NUnit
{
    [TestFixture]
    public class ClientNUnitTest
    {
        private Client client;

        [SetUp]
        public void Setup()
        {
            client = new Client();
        }

        [Test]
        public void CreateFullName_InputFirstAndLastName_ReturnFullName()
        {
            // arrange

            // act
            client.CreateFullName("Jose", "Luis");

            // asserts
            Assert.That(client.ClientName, Is.EqualTo("Jose Luis"));
            Assert.That(client.ClientName, Is.EqualTo("Jose Luis"));
            Assert.That(client.ClientName, Does.Contain("Luis"));
            Assert.That(client.ClientName, Does.Contain("luis").IgnoreCase);
            Assert.That(client.ClientName, Does.StartWith("Jose"));
            Assert.That(client.ClientName, Does.EndWith("Luis"));
        }

        [Test]
        public void ClientName_NoValue_ReturnsNull()
        {
            // asserts
            Assert.That(client.ClientName, Is.Null);
        }

        [Test]
        public void DiscountEvaluation_DefaultClient_ReturnsDiscountInRange()
        {
            int discount = client.Discount;
            Assert.That(discount, Is.InRange(5, 24));
        }

        [Test]
        public void CreateFullName_InputFirstName_ReturnsNotNull()
        {
            client.CreateFullName("Jose", "");
            Assert.That(client.ClientName, Is.Not.Null);
            Assert.That(string.IsNullOrEmpty(client.ClientName), Is.False);
        }

        [Test]
        public void ClientName_InputBlankName_ThrowException()
        {
            var exceptionDetail = Assert.Throws<ArgumentException>(() => client.CreateFullName("", "Luis"));
            Assert.Multiple(() =>
            {
                Assert.That(exceptionDetail.Message, Is.EqualTo("The name is blank"));

                Assert.That(() =>
                    client.CreateFullName("", "Drez"), Throws.ArgumentException.With.Message.EqualTo("The name is blank")
                );
            });
            Assert.Throws<ArgumentException>(() => client.CreateFullName("", "Luis"));
            Assert.That(() =>
                client.CreateFullName("", "Luis"), Throws.ArgumentException
            );
        }

        [Test]
        public void GetClientDetail_CreateClientWithLessThan500OrderTotal_ReturnsBasicClient()
        {
            client.OrderTotal = 150;
            var result = client.GetClientDetail();
            Assert.That(result, Is.TypeOf<BasicClient>());
        }

        [Test]
        public void GetClientDetail_CreateClientWithMoreThan500OrderTotal_ReturnsPremiumClient()
        {
            client.OrderTotal = 700;
            var result = client.GetClientDetail();
            Assert.That(result, Is.TypeOf<PremiumClient>());
        }
    }
}
