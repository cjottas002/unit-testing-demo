using DemoLibrary.Accounts;
using DemoLibrary.Clients;
using DemoLibrary.Logging;
using Moq;
using Xunit;

namespace DemoLibrary.xUnit.Accounts;

public class BankAccountXUnitTest
{
    [Fact]
    public void DepositInputAmount100FakeLoggerReturnsTrue()
    {
        // Arrange
        var bankAccount = new BankAccount(new FakeLogger());

        // Act
        var result = bankAccount.Deposit(100);

        // Assert
        Assert.True(result);
        Assert.Equal(100, bankAccount.GetBalance());
    }

    [Fact]
    public void DepositInputAmount100MockingReturnsTrue()
    {
        // Arrange
        var mocking = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(mocking.Object);

        // Act
        var result = bankAccount.Deposit(100);

        // Assert
        Assert.True(result);
        Assert.Equal(100, bankAccount.GetBalance());
    }

    [Theory]
    [InlineData(200, 100)]
    [InlineData(200, 150)]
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
        Assert.True(result);
    }

    [Theory]
    [InlineData(200, 300)]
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
        Assert.False(result);
    }

    [Theory]
    [InlineData(100, 100, true)]
    [InlineData(200, 300, false)]
    public void WithdrawLogsInOrderAndUpdatesBalanceOnlyWhenCovered(int balance, int amount, bool isCovered)
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        var account = new BankAccount(loggerMock.Object) { Balance = balance };
        int? balanceWhenLoggingWithdrawal = null;
        int? balanceWhenLoggingResult = null;
        loggerMock.Setup(logger => logger.LogDatabase($"Withdrawal amount: {amount}"))
            .Callback(() => balanceWhenLoggingWithdrawal = account.GetBalance());
        loggerMock.Setup(logger => logger.LogBalanceAfterWithdrawal(balance - amount))
            .Callback(() => balanceWhenLoggingResult = account.GetBalance())
            .Returns(isCovered);
        var expectedBalance = isCovered ? balance - amount : balance;
        string[] expectedCalls = isCovered
            ? [nameof(IGeneralLogger.LogDatabase), nameof(IGeneralLogger.LogBalanceAfterWithdrawal)]
            : [nameof(IGeneralLogger.LogBalanceAfterWithdrawal)];

        // Act
        var result = account.Withdraw(amount);

        // Assert
        Assert.Equal(isCovered, result);
        Assert.Equal(expectedCalls, loggerMock.Invocations.Select(call => call.Method.Name));
        Assert.Equal(isCovered ? balance : null, balanceWhenLoggingWithdrawal);
        Assert.Equal(expectedBalance, balanceWhenLoggingResult);
        Assert.Equal(expectedBalance, account.GetBalance());
    }

    [Fact]
    public void GeneralLoggerReturnsLowercaseMessage()
    {
        // Arrange
        var logger = new GeneralLogger();

        // Act
        var result = logger.MessageWithReturnStr("helLO WOrld");

        // Assert
        Assert.Equal("hello world", result);
    }

    [Fact]
    public void BankAccountGeneralLoggerLogMockingOutputReturnsTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        var testText = "hello";

        loggerMock.Setup(u => u.MessageWithOutParameterReturnBoolean(It.IsAny<string>(), out testText)).Returns(true);

        // Act
        var result = loggerMock.Object.MessageWithOutParameterReturnBoolean("Jose", out var outParameter);

        // Assert
        Assert.True(result);
        Assert.Equal(testText, outParameter);
    }

    [Fact]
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
        Assert.True(matched);
        Assert.False(unmatched);
    }

    [Fact]
    public void BankAccountGeneralLoggerLogMockingPropertyPriorityTypeReturnsTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        // SetupAllProperties hace que las propiedades del mock recuerden el valor asignado.
        loggerMock.SetupAllProperties();

        loggerMock.Setup(u => u.LoggerType).Returns("warning");
        loggerMock.Setup(u => u.LoggerPriority).Returns(10);

        // Act
        loggerMock.Object.LoggerPriority = 100;

        // Assert
        Assert.Multiple(() =>
        {
            Assert.Equal("warning", loggerMock.Object.LoggerType);
            Assert.Equal(10, loggerMock.Object.LoggerPriority);
        });

        // Arrange: Preparar el primer callback.
        var tempText = "jose";
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

        // Act
        loggerMock.Object.LogDatabase("luis"); // El callback concatena 'jose' y 'luis'.

        // Assert
        Assert.Equal("joseluis", tempText);

        // Arrange: Preparar el segundo callback.
        var counter = 5;
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => counter++);

        // Act
        loggerMock.Object.LogDatabase("luis");

        // Assert
        Assert.Equal(6, counter);
    }

    [Fact]
    public void BankAccountLoggerVerifyExample()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();

        var bankAccount = new BankAccount(loggerMock.Object);

        // Act
        bankAccount.Deposit(100);

        // Assert
        Assert.Equal(100, bankAccount.GetBalance());

        // Verify comprueba cuántas veces se invocó Message.
        loggerMock.Verify(u => u.Message(It.IsAny<string>()), Times.Exactly(3));
        loggerMock.Verify(u => u.Message("localhost.com"), Times.AtLeastOnce);
        loggerMock.VerifySet(u => u.LoggerPriority = 100, Times.Once);
        loggerMock.VerifyGet(u => u.LoggerPriority, Times.Once);
        Assert.Equal(
            ["Message", "Message", "Message", "set_LoggerPriority", "get_LoggerPriority"],
            loggerMock.Invocations.Select(call => call.Method.Name));
    }
}
