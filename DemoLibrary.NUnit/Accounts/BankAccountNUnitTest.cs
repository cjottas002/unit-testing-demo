using DemoLibrary.Accounts;
using DemoLibrary.Clients;
using DemoLibrary.Logging;
using Moq;

namespace DemoLibrary.NUnit.Accounts;

[TestFixture]
public class BankAccountNUnitTest
{
    [Test]
    public void DepositInputAmount100FakeLoggerReturnsTrue()
    {
        // Arrange
        var bankAccount = new BankAccount(new FakeLogger());

        // Act
        var result = bankAccount.Deposit(100);

        // Assert
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));
    }

    [Test]
    public void DepositInputAmount100MockingReturnsTrue()
    {
        // Arrange
        var mocking = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(mocking.Object);

        // Act
        var result = bankAccount.Deposit(100);

        // Assert
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));
    }

    [Test]
    [TestCase(200, 100)]
    [TestCase(200, 150)]
    public void WithdrawWithSufficientBalanceReturnsTrue(int balance, int withdrawal)
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        var remainingBalance = balance - withdrawal;
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(remainingBalance)).Returns(true);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act
        var result = bankAccount.Withdraw(withdrawal);

        // Assert
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(remainingBalance));
    }

    [Test]
    [TestCase(200, 300)]
    public void WithdrawWithInsufficientBalanceReturnsFalse(int balance, int withdrawal)
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(balance - withdrawal)).Returns(false);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act
        var result = bankAccount.Withdraw(withdrawal);

        // Assert
        loggerMock.Verify(u => u.LogBalanceAfterWithdrawal(balance - withdrawal), Times.Once);
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(balance));
    }

    [Test]
    public void BankAccountGeneralLoggerLogMockingReturnsTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        const string testText = "hello world";

        loggerMock.Setup(u => u.MessageWithReturnStr(It.IsAny<string>())).Returns<string>(str => str.ToLowerInvariant());

        // Act
        var result = loggerMock.Object.MessageWithReturnStr("helLO WOrld");

        // Assert
        Assert.That(result, Is.EqualTo(testText));
    }

    [Test]
    public void BankAccountGeneralLoggerLogMockingOutputReturnsTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        var testText = "hello";

        loggerMock.Setup(u => u.MessageWithOutParameterReturnBoolean(It.IsAny<string>(), out testText)).Returns(true);

        // Act
        var result = loggerMock.Object.MessageWithOutParameterReturnBoolean("Jose", out var outParameter);

        // Assert
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(outParameter, Is.EqualTo(testText));
    }

    [Test]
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
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(matched, Is.True);
        Assert.That(unmatched, Is.False);
    }

    [Test]
    public void BankAccountGeneralLoggerLogMockingPropertyPriorityTypeReturnsTrue()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();
        // SetupAllProperties hace que las propiedades del mock recuerden el valor asignado.
        loggerMock.SetupAllProperties();

        loggerMock.Setup(u => u.LoggerPriority).Returns(10);

        // Act
        loggerMock.Object.LoggerType = "warning";
        loggerMock.Object.LoggerPriority = 100;

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(loggerMock.Object.LoggerType, Is.EqualTo("warning"));
            Assert.That(loggerMock.Object.LoggerPriority, Is.EqualTo(10));
        }

        // Arrange: Preparar el primer callback.
        var tempText = "jose";
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

        // Act
        loggerMock.Object.LogDatabase("luis"); // El callback concatena 'jose' y 'luis'.

        // Assert
        Assert.That(tempText, Is.EqualTo("joseluis"));

        // Arrange: Preparar el segundo callback.
        var counter = 5;
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => counter++);

        // Act
        loggerMock.Object.LogDatabase("luis");

        // Assert
        Assert.That(counter, Is.EqualTo(6));
    }

    [Test]
    public void BankAccountLoggerVerifyExample()
    {
        // Arrange
        var loggerMock = new Mock<IGeneralLogger>();

        var bankAccount = new BankAccount(loggerMock.Object);

        // Act
        bankAccount.Deposit(100);

        // Assert
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));

        // Verify comprueba cuántas veces se invocó Message.
        loggerMock.Verify(u => u.Message(It.IsAny<string>()), Times.Exactly(3));
        loggerMock.Verify(u => u.Message("localhost.com"), Times.AtLeastOnce);
        loggerMock.VerifySet(u => u.LoggerPriority = 100, Times.Once);
        loggerMock.VerifyGet(u => u.LoggerPriority, Times.Once);
    }
}
