using DemoLibrary.Accounts;
using DemoLibrary.Clients;
using DemoLibrary.Logging;
using Moq;

namespace DemoLibrary.MsTest.Accounts;

[TestClass]
public class BankAccountMsTest
{
    [TestMethod]
    public void DepositInputAmount100FakeLoggerReturnsTrue()
    {
        // Arrange
        var bankAccount = new BankAccount(new FakeLogger());

        // Act
        var result = bankAccount.Deposit(100);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(100, bankAccount.GetBalance());
    }

    [TestMethod]
    public void DepositInputAmount100MockingReturnsTrue()
    {
        // Arrange
        var mocking = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(mocking.Object);

        // Act
        var result = bankAccount.Deposit(100);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(100, bankAccount.GetBalance());
    }

    [TestMethod]
    [DataRow(200, 100)]
    [DataRow(200, 150)]
    public void WithdrawWithSufficientBalanceReturnsTrue(int balance, int withdrawal)
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true);
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.Is<int>(x => x > 0))).Returns(true);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act
        var result = bankAccount.Withdraw(withdrawal);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    [DataRow(200, 300)]
    public void WithdrawWithInsufficientBalanceReturnsFalse(int balance, int withdrawal)
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.IsInRange(int.MinValue, -1, Moq.Range.Inclusive))).Returns(false);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act
        var result = bankAccount.Withdraw(withdrawal);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void BankAccountGeneralLoggerLogMockingReturnsTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        const string testText = "hello world";

        loggerMock.Setup(u => u.MessageWithReturnStr(It.IsAny<string>())).Returns<string>(str => str.ToLowerInvariant());

        // Act
        var result = loggerMock.Object.MessageWithReturnStr("helLO WOrld");

        // Assert
        Assert.AreEqual(testText, result);
    }

    [TestMethod]
    public void BankAccountGeneralLoggerLogMockingOutputReturnsTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        var testText = "hello";

        loggerMock.Setup(u => u.MessageWithOutParameterReturnBoolean(It.IsAny<string>(), out testText)).Returns(true);

        // Act
        var result = loggerMock.Object.MessageWithOutParameterReturnBoolean("Jose", out var outParameter);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(testText, outParameter);
    }

    [TestMethod]
    public void BankAccountGeneralLoggerLogMockingObjectRefReturnTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();

        var client = new Client();
        var unusedClient = new Client();
        var matchingClient = client;

        loggerMock.Setup(u => u.MessageWithObjectReferenceReturnBoolean(ref matchingClient)).Returns(true);

        // Act
        var matched = loggerMock.Object.MessageWithObjectReferenceReturnBoolean(ref client);
        var unmatched = loggerMock.Object.MessageWithObjectReferenceReturnBoolean(ref unusedClient);

        // Assert
        Assert.IsTrue(matched);
        Assert.IsFalse(unmatched);
    }

    [TestMethod]
    public void BankAccountGeneralLoggerLogMockingPropertyPriorityTypeReturnsTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.SetupAllProperties();

        loggerMock.Setup(u => u.LoggerType).Returns("warning");
        loggerMock.Setup(u => u.LoggerPriority).Returns(10);

        // Act
        loggerMock.Object.LoggerPriority = 100;

        // Assert
        Assert.AreEqual("warning", loggerMock.Object.LoggerType);
        Assert.AreEqual(10, loggerMock.Object.LoggerPriority);

        // Arrange: Preparar el primer callback.
        var tempText = "jose";
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

        // Act
        loggerMock.Object.LogDatabase("luis");

        // Assert
        Assert.AreEqual("joseluis", tempText);

        // Arrange: Preparar el segundo callback.
        var counter = 5;
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => counter++);

        // Act
        loggerMock.Object.LogDatabase("luis");

        // Assert
        Assert.AreEqual(6, counter);
    }

    [TestMethod]
    public void BankAccountLoggerVerifyExample()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();

        var bankAccount = new BankAccount(loggerMock.Object);

        // Act
        bankAccount.Deposit(100);

        // Assert
        Assert.AreEqual(100, bankAccount.GetBalance());

        // Verify comprueba cuántas veces se invocó Message.
        loggerMock.Verify(u => u.Message(It.IsAny<string>()), Times.Exactly(3));
        loggerMock.Verify(u => u.Message("localhost.com"), Times.AtLeastOnce);
        loggerMock.VerifySet(u => u.LoggerPriority = 100, Times.Once);
        loggerMock.VerifyGet(u => u.LoggerPriority, Times.Once);
    }
}
