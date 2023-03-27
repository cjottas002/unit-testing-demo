using System;
using DemoLibrary;
using Moq;

namespace DemoLibrary.MSTest
{
    [TestClass]
    public class BankAccountMSTest
    {
        [TestMethod]
        public void Deposit_InputAmount100FakeLogger_ReturnsTrue()
        {
            // arrange
            var bankAccount = new BankAccount(new FakeLogger());

            // act
            var result = bankAccount.Deposit(100);

            // assert
            Assert.IsTrue(result);
            Assert.AreEqual(100, bankAccount.GetBalance());
        }

        [TestMethod]
        public void Deposit_InputAmount100Mocking_ReturnsTrue()
        {
            var mocking = new Mock<IGeneralLogger>();
            var bankAccount = new BankAccount(mocking.Object);

            var result = bankAccount.Deposit(100);

            Assert.IsTrue(result);
            Assert.AreEqual(100, bankAccount.GetBalance());
        }

        [TestMethod]
        [DataRow(200, 100)]
        [DataRow(200, 150)]
        public void Withdraw_Withdraw100WithBalance200_ReturnsTrue(int balance, int withdrawal)
        {
            var loggerMock = new Mock<IGeneralLogger>();
            loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true);
            loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.Is<int>(x => x > 0))).Returns(true);

            var bankAccount = new BankAccount(loggerMock.Object);
            bankAccount.Deposit(balance);

            var result = bankAccount.Withdraw(withdrawal);

            Assert.IsTrue(result);
        }

        [TestMethod]
        [DataRow(200, 300)]
        public void Withdraw_Withdraw300WithBalance200_ReturnsFalse(int balance, int withdrawal)
        {
            var loggerMock = new Mock<IGeneralLogger>();
            loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.IsInRange<int>(int.MinValue, -1, Moq.Range.Inclusive))).Returns(false);

            var bankAccount = new BankAccount(loggerMock.Object);
            bankAccount.Deposit(balance);

            var result = bankAccount.Withdraw(withdrawal);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void BankAccountGeneralLogger_LogMocking_ReturnsTrue()
        {
            var loggerMock = new Mock<IGeneralLogger>();
            string testText = "hello world";

            loggerMock.Setup(u => u.MessageWithReturnStr(It.IsAny<string>())).Returns<string>(str => str.ToLower());

            var result = loggerMock.Object.MessageWithReturnStr("helLO WOrld");

            Assert.AreEqual(testText, result);
        }

        [TestMethod]
        public void BankAccountGeneralLogger_LogMockingOutput_ReturnsTrue()
        {
            var loggerMock = new Mock<IGeneralLogger>();
            string testText = "hello";

            loggerMock.Setup(u => u.MessageWithOutParameterReturnBoolean(It.IsAny<string>(), out testText)).Returns(true);

            string outParameter = string.Empty;
            var result = loggerMock.Object.MessageWithOutParameterReturnBoolean("Jose", out outParameter);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void BankAccountGeneralLogger_LogMockingObjectRef_ReturnTrue()
        {
            var loggerMock = new Mock<IGeneralLogger>();

            var client = new Client();
            var unusedClient = new Client();

            loggerMock.Setup(u => u.MessageWithObjectReferenceReturnBoolean(ref client)).Returns(true);

            Assert.IsTrue(loggerMock.Object.MessageWithObjectReferenceReturnBoolean(ref client));
            Assert.IsFalse(loggerMock.Object.MessageWithObjectReferenceReturnBoolean(ref unusedClient));
        }

        [TestMethod]
        public void BankAccountGeneralLogger_LogMockingPropertyPriorityType_ReturnsTrue()
        {
            var loggerMock = new Mock<IGeneralLogger>();
            loggerMock.SetupAllProperties();

            loggerMock.Setup(u => u.LoggerType).Returns("warning");
            loggerMock.Setup(u => u.LoggerPriority).Returns(10);

            loggerMock.Object.LoggerPriority = 100;

            Assert.AreEqual("warning", loggerMock.Object.LoggerType);
            Assert.AreEqual(10, loggerMock.Object.LoggerPriority);

            // CALLBACKS
            string tempText = "jose";
            loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

            loggerMock.Object.LogDatabase("luis");

            Assert.AreEqual("joseluis", tempText);

            int counter = 5;
            loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => counter++);

            loggerMock.Object.LogDatabase("luis");

            Assert.AreEqual(6, counter);
        }

        [TestMethod]
        public void BankAccountLogger_VerifyExample()
        {
            var loggerMock = new Mock<IGeneralLogger>();

            var bankAccount = new BankAccount(loggerMock.Object);
            bankAccount.Deposit(100);

            Assert.AreEqual(100, bankAccount.GetBalance());

            // Verify how many times the mock is calling the Message method
            loggerMock.Verify(u => u.Message(It.IsAny<string>()), Times.Exactly(3));
            loggerMock.Verify(u => u.Message("localhost.com"), Times.AtLeastOnce);
            loggerMock.VerifySet(u => u.LoggerPriority = 100, Times.Once);
            loggerMock.VerifyGet(u => u.LoggerPriority, Times.Once);
        }
    }
}
