using System;
using System.Linq;
using UnitTestingDemo.Library.Accounts;
using UnitTestingDemo.Library.Logging;
using Moq;

namespace UnitTestingDemo.NUnit.Accounts;

[TestFixture]
public class BankAccountNUnitTest
{
    [Test]
    public void DepositInputAmount100FakeLoggerReturnsTrue()
    {
        // Arrange: Se crea una cuenta vacía con un registrador de prueba que no escribe en consola.
        var bankAccount = new BankAccount(new FakeLogger());

        // Act: Se ingresan 100 en la cuenta.
        var result = bankAccount.Deposit(100);

        // Assert: El ingreso se confirma y el saldo refleja el importe completo.
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));
    }

    [Test]
    public void DepositInputAmount100MockingReturnsTrue()
    {
        // Arrange: Se inyecta un mock del registrador para aislar la cuenta de sus dependencias.
        var mocking = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(mocking.Object);

        // Act: Se ingresan 100 usando la cuenta que recibe el mock.
        var result = bankAccount.Deposit(100);

        // Assert: El ingreso se confirma y aumenta el saldo aunque el registrador sea un doble de prueba.
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));
    }

    [Test]
    [TestCase(0)]
    [TestCase(-500)]
    public void DepositNonPositiveAmountThrowsAndKeepsBalance(int amount)
    {
        // Arrange: Se parte de una cuenta con saldo para detectar cualquier cambio indebido.
        var loggerMock = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(loggerMock.Object) { Balance = 100 };

        // Act: Se intenta ingresar un importe que no es positivo.
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => bankAccount.Deposit(amount));

        // Assert: La excepción señala el importe, el saldo se conserva y no se registra ninguna operación.
        loggerMock.VerifyNoOtherCalls();
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(exception?.ParamName, Is.EqualTo("amount"));
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));
    }

    [Test]
    [TestCase(200, 100)]
    [TestCase(200, 150)]
    [TestCase(200, 200)]
    public void WithdrawWithSufficientBalanceReturnsTrue(int balance, int withdrawal)
    {
        // Arrange: Se carga el saldo inicial. El mock devuelve false por defecto, así que no puede aportar el resultado esperado.
        var loggerMock = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act: Se retira el importe indicado por el caso parametrizado.
        var result = bankAccount.Withdraw(withdrawal);

        // Assert: El retiro se confirma, descuenta el importe y registra un saldo que no es negativo.
        loggerMock.Verify(u => u.LogBalanceAfterWithdrawal(It.Is<int>(x => x >= 0)), Times.Once);
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(balance - withdrawal));
    }

    [Test]
    [TestCase(200, 201)]
    [TestCase(200, 300)]
    public void WithdrawWithInsufficientBalanceReturnsFalse(int balance, int withdrawal)
    {
        // Arrange: Se carga un saldo menor que el importe solicitado. El registrador responde true para comprobar que no decide el resultado.
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.IsAny<int>())).Returns(true);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act: Se intenta retirar más de lo que hay en la cuenta.
        var result = bankAccount.Withdraw(withdrawal);

        // Assert: El intento se rechaza, conserva el saldo y registra el descubierto que habría producido.
        loggerMock.Verify(u => u.LogBalanceAfterWithdrawal(It.IsInRange(int.MinValue, -1, Moq.Range.Inclusive)), Times.Once);
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(balance));
    }

    [Test]
    [TestCase(0)]
    [TestCase(-50)]
    public void WithdrawNonPositiveAmountThrowsAndKeepsBalance(int amount)
    {
        // Arrange: Se parte de una cuenta con saldo para detectar cualquier cambio indebido.
        var loggerMock = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(loggerMock.Object) { Balance = 100 };

        // Act: Se intenta retirar un importe que no es positivo.
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => bankAccount.Withdraw(amount));

        // Assert: La excepción señala el importe, el saldo se conserva y no se registra ninguna operación.
        loggerMock.VerifyNoOtherCalls();
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(exception?.ParamName, Is.EqualTo("amount"));
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));
    }

    [Test]
    [TestCase(100, 100, true)]
    [TestCase(200, 300, false)]
    public void WithdrawLogsInOrderAndUpdatesBalanceOnlyWhenCovered(int balance, int amount, bool isCovered)
    {
        // Arrange: Se capturan las llamadas al registrador y el saldo en cada una para comparar ambos caminos.
        var loggerMock = new Mock<IGeneralLogger>();
        var account = new BankAccount(loggerMock.Object) { Balance = balance };
        int? balanceWhenLoggingWithdrawal = null;
        int? balanceWhenLoggingResult = null;
        loggerMock.Setup(logger => logger.LogDatabase($"Withdrawal amount: {amount}"))
            .Callback(() => balanceWhenLoggingWithdrawal = account.GetBalance());
        loggerMock.Setup(logger => logger.LogBalanceAfterWithdrawal(balance - amount))
            .Callback(() => balanceWhenLoggingResult = account.GetBalance());
        int? expectedBalanceWhenLoggingWithdrawal = isCovered ? balance : null;
        int? expectedBalance = isCovered ? balance - amount : balance;
        string[] expectedCalls = isCovered
            ? [nameof(IGeneralLogger.LogDatabase), nameof(IGeneralLogger.LogBalanceAfterWithdrawal)]
            : [nameof(IGeneralLogger.LogBalanceAfterWithdrawal)];

        // Act: Se prueba un retiro por el saldo exacto y otro que supera el disponible.
        var result = account.Withdraw(amount);

        // Assert: El retiro válido registra la operación antes de cambiar el saldo. El rechazado conserva el saldo y solo registra el resultado.
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.EqualTo(isCovered));
        Assert.That(loggerMock.Invocations.Select(call => call.Method.Name), Is.EqualTo(expectedCalls));
        Assert.That(balanceWhenLoggingWithdrawal, Is.EqualTo(expectedBalanceWhenLoggingWithdrawal));
        Assert.That(balanceWhenLoggingResult, Is.EqualTo(expectedBalance));
        Assert.That(account.GetBalance(), Is.EqualTo(expectedBalance));
    }

    [Test]
    public void BankAccountLoggerVerifyExample()
    {
        // Arrange: Se crea una cuenta con un mock que registra las invocaciones.
        var loggerMock = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(loggerMock.Object);
        string[] expectedCalls = ["Message", "Message", "Message", "set_LoggerPriority", "get_LoggerPriority"];

        // Act: Se realiza un depósito para activar los mensajes y el acceso a la prioridad.
        bankAccount.Deposit(100);

        // Assert: Se verifican el saldo y la secuencia completa: primero los tres mensajes, después la escritura y la lectura de la prioridad.
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));

        // Verify comprueba cuántas veces se invocó Message.
        loggerMock.Verify(u => u.Message(It.IsAny<string>()), Times.Exactly(3));
        loggerMock.Verify(u => u.Message("localhost.com"), Times.AtLeastOnce);
        loggerMock.VerifySet(u => u.LoggerPriority = 100, Times.Once);
        loggerMock.VerifyGet(u => u.LoggerPriority, Times.Once);
        Assert.That(loggerMock.Invocations.Select(call => call.Method.Name), Is.EqualTo(expectedCalls));
    }
}
