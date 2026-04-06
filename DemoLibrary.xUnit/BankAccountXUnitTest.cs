using System;
using DemoLibrary;
using Moq;
using Xunit;

namespace DemoLibrary.xUnit
{

    public class BankAccountXUnitTest
    {
        [Fact]
        public void Deposit_InputAmount100FakeLogger_ReturnsTrue()
        {
            // arrange
            var bankAccount = new BankAccount(new FakeLogger());

            // act
            var result = bankAccount.Deposit(100);

            // assert
            Assert.True(result);
            Assert.Equal(100, bankAccount.GetBalance());
        }

        [Fact]
        public void Deposit_InputAmount100Mocking_ReturnsTrue()
        {
            var mocking = new Mock<IGeneralLogger>();
            // arrange
            var bankAccount = new BankAccount(mocking.Object);

            // act
            var result = bankAccount.Deposit(100);

            // assert
            Assert.True(result);
            Assert.Equal(100, bankAccount.GetBalance());
        }

        [Theory]
        [InlineData(200, 100)]
        [InlineData(200, 150)]
        public void Withdraw_Withdraw100WithBalance200_ReturnsTrue(int balance, int withdrawal)
        {
            var loggerMock = new Mock<IGeneralLogger>();
            loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true);
            loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.Is<int>(x => x > 0))).Returns(true);

            var bankAccount = new BankAccount(loggerMock.Object);
            bankAccount.Deposit(balance);

            var result = bankAccount.Withdraw(withdrawal);

            Assert.True(result);
        }

        [Theory]
        [InlineData(200, 300)]
        public void Withdraw_Withdraw300WithBalance200_ReturnsFalse(int balance, int withdrawal)
        {
            var loggerMock = new Mock<IGeneralLogger>();
            loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.IsInRange<int>(int.MinValue, -1, Moq.Range.Inclusive))).Returns(false);

            var bankAccount = new BankAccount(loggerMock.Object);
            bankAccount.Deposit(balance);

            var result = bankAccount.Withdraw(withdrawal);

            Assert.False(result);
        }

        [Fact]
        public void BankAccountGeneralLogger_LogMocking_ReturnsTrue()
        {
            var loggerMock = new Mock<IGeneralLogger>();
            string testText = "hello world";

            loggerMock.Setup(u => u.MessageWithReturnStr(It.IsAny<string>())).Returns<string>(str => str.ToLower());

            var result = loggerMock.Object.MessageWithReturnStr("helLO WOrld");

            Assert.Equal(testText, result);
        }

        [Fact]
        public void BankAccountGeneralLogger_LogMockingOutput_ReturnsTrue()
        {
            var loggerMock = new Mock<IGeneralLogger>();
            string testText = "hello";

            loggerMock.Setup(u => u.MessageWithOutParameterReturnBoolean(It.IsAny<string>(), out testText)).Returns(true);

            string outParameter = string.Empty;
            var result = loggerMock.Object.MessageWithOutParameterReturnBoolean("Jose", out outParameter);

            Assert.True(result);
        }

        [Fact]
        public void BankAccountGeneralLogger_LogMockingObjectRef_ReturnTrue()
        {
            var loggerMock = new Mock<IGeneralLogger>();

            var client = new Client();
            var unusedClient = new Client();

            loggerMock.Setup(u => u.MessageWithObjectReferenceReturnBoolean(ref client)).Returns(true);

            Assert.True(loggerMock.Object.MessageWithObjectReferenceReturnBoolean(ref client));
            Assert.False(loggerMock.Object.MessageWithObjectReferenceReturnBoolean(ref unusedClient));
        }

        [Fact]
        public void BankAccountGeneralLogger_LogMockingPropertyPriorityType_ReturnsTrue()
        {
            var loggerMock = new Mock<IGeneralLogger>();
            // For a mock object property to be set directly, the SetupAllProperties method must be called
            loggerMock.SetupAllProperties();

            loggerMock.Setup(u => u.LoggerType).Returns("warning");
            loggerMock.Setup(u => u.LoggerPriority).Returns(10);

            loggerMock.Object.LoggerPriority = 100;
            Assert.Multiple(() =>
            {
                Assert.Equal("warning", loggerMock.Object.LoggerType);
                Assert.Equal(10, loggerMock.Object.LoggerPriority);
            });

            // CALLBACKS
            string tempText = "jose";
            loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

            loggerMock.Object.LogDatabase("luis"); // joseluis

            Assert.Equal("joseluis", tempText);

            int counter = 5;
            loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => counter++);

            loggerMock.Object.LogDatabase("luis");

            Assert.Equal(6, counter);
        }

        [Fact]
        public void BankAccountLogger_VerifyExample()
        {
            var loggerMock = new Mock<IGeneralLogger>();

            var bankAccount = new BankAccount(loggerMock.Object);
            bankAccount.Deposit(100);

            Assert.Equal(100, bankAccount.GetBalance());

            // Verify how many times the mock is calling the Message method
            loggerMock.Verify(u => u.Message(It.IsAny<string>()), Times.Exactly(3));
            loggerMock.Verify(u => u.Message("localhost.com"), Times.AtLeastOnce);
            loggerMock.VerifySet(u => u.LoggerPriority = 100, Times.Once);
            loggerMock.VerifyGet(u => u.LoggerPriority, Times.Once);
        }
    }
}
