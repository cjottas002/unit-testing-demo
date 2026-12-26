using UnitTestingDemo.Library.Accounts;
using UnitTestingDemo.Library.Clients;
using UnitTestingDemo.Library.Logging;
using Moq;
using Xunit;

namespace UnitTestingDemo.XUnit.Accounts;

public class BankAccountXUnitTest
{
    [Fact]
    public void DepositInputAmount100FakeLoggerReturnsTrue()
    {
        // Arrange: Se crea una cuenta vacía con un registrador de prueba que no escribe en consola.
        var bankAccount = new BankAccount(new FakeLogger());

        // Act: Se ingresan 100 en la cuenta.
        var result = bankAccount.Deposit(100);

        // Assert: El ingreso se confirma y el saldo refleja el importe completo.
        Assert.True(result);
        Assert.Equal(100, bankAccount.GetBalance());
    }

    [Fact]
    public void DepositInputAmount100MockingReturnsTrue()
    {
        // Arrange: Se inyecta un mock del registrador para aislar la cuenta de sus dependencias.
        var mocking = new Mock<IGeneralLogger>();
        var bankAccount = new BankAccount(mocking.Object);

        // Act: Se ingresan 100 usando la cuenta que recibe el mock.
        var result = bankAccount.Deposit(100);

        // Assert: El ingreso se confirma y aumenta el saldo aunque el registrador sea un doble de prueba.
        Assert.True(result);
        Assert.Equal(100, bankAccount.GetBalance());
    }

    [Theory]
    [InlineData(200, 100)]
    [InlineData(200, 150)]
    public void WithdrawWithSufficientBalanceReturnsTrue(int balance, int withdrawal)
    {
        // Arrange: Se carga el saldo inicial y se configura el registrador para confirmar un saldo positivo.
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true);
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.Is<int>(x => x > 0))).Returns(true);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act: Se retira el importe indicado por el caso parametrizado.
        var result = bankAccount.Withdraw(withdrawal);

        // Assert: El retiro devuelve true porque queda saldo disponible.
        Assert.True(result);
    }

    [Theory]
    [InlineData(200, 300)]
    public void WithdrawWithInsufficientBalanceReturnsFalse(int balance, int withdrawal)
    {
        // Arrange: Se carga un saldo menor que el importe solicitado y se configura el resultado del registro.
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(It.IsInRange(int.MinValue, -1, Moq.Range.Inclusive))).Returns(false);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act: Se intenta retirar más de lo que hay en la cuenta.
        var result = bankAccount.Withdraw(withdrawal);

        // Assert: El intento devuelve false cuando el importe supera el saldo.
        Assert.False(result);
    }

    [Theory]
    [InlineData(100, 100, true)]
    [InlineData(200, 300, false)]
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
            .Callback(() => balanceWhenLoggingResult = account.GetBalance())
            .Returns(isCovered);
        var expectedBalance = isCovered ? balance - amount : balance;
        string[] expectedCalls = isCovered
            ? [nameof(IGeneralLogger.LogDatabase), nameof(IGeneralLogger.LogBalanceAfterWithdrawal)]
            : [nameof(IGeneralLogger.LogBalanceAfterWithdrawal)];

        // Act: Se prueba un retiro por el saldo exacto y otro que supera el disponible.
        var result = account.Withdraw(amount);

        // Assert: El retiro válido registra la operación antes de cambiar el saldo. El rechazado conserva el saldo y solo registra el resultado.
        Assert.Equal(isCovered, result);
        Assert.Equal(expectedCalls, loggerMock.Invocations.Select(call => call.Method.Name));
        Assert.Equal(isCovered ? balance : null, balanceWhenLoggingWithdrawal);
        Assert.Equal(expectedBalance, balanceWhenLoggingResult);
        Assert.Equal(expectedBalance, account.GetBalance());
    }

    [Fact]
    public void GeneralLoggerReturnsLowercaseMessage()
    {
        // Arrange: Se crea el registrador real para comprobar su implementación.
        var logger = new GeneralLogger();

        // Act: Se registra un texto que mezcla mayúsculas y minúsculas.
        var result = logger.MessageWithReturnStr("helLO WOrld");

        // Assert: El texto devuelto está íntegramente en minúsculas.
        Assert.Equal("hello world", result);
    }

    [Fact]
    public void BankAccountGeneralLoggerLogMockingOutputReturnsTrue()
    {
        // Arrange: Se configura el mock para asignar el texto esperado al parámetro out y devolver true.
        var loggerMock = new Mock<IGeneralLogger>();
        var testText = "hello";

        loggerMock.Setup(u => u.MessageWithOutParameterReturnBoolean(It.IsAny<string>(), out testText)).Returns(true);

        // Act: Se invoca el método con una entrada distinta y se captura su salida.
        var result = loggerMock.Object.MessageWithOutParameterReturnBoolean("Jose", out var outParameter);

        // Assert: Se verifican por separado el retorno booleano y el texto escrito en out.
        Assert.True(result);
        Assert.Equal(testText, outParameter);
    }

    [Fact]
    public void BankAccountGeneralLoggerLogMockingObjectRefReturnTrue()
    {
        // Arrange: Se crean dos clientes y se configura el mock para reconocer solo la referencia del primero.
        var loggerMock = new Mock<IGeneralLogger>();

        var client = new Client();
        var unusedClient = new Client();
        var matchingClient = client;

        loggerMock.Setup(u => u.MessageWithObjectReferenceReturnBoolean(ref matchingClient)).Returns(true);

        // Act: Se invoca el método con ambos clientes mediante ref.
        var matched = loggerMock.Object.MessageWithObjectReferenceReturnBoolean(ref client);
        var unmatched = loggerMock.Object.MessageWithObjectReferenceReturnBoolean(ref unusedClient);

        // Assert: Solo la instancia configurada devuelve true, aunque ambas pertenezcan al mismo tipo.
        Assert.True(matched);
        Assert.False(unmatched);
    }

    [Fact]
    public void BankAccountGeneralLoggerLogMockingPropertyPriorityTypeReturnsTrue()
    {
        // Arrange: Se configura el mock para controlar qué valores devuelven las propiedades.
        var loggerMock = new Mock<IGeneralLogger>();
        // SetupAllProperties hace que las propiedades del mock recuerden el valor asignado.
        loggerMock.SetupAllProperties();

        loggerMock.Setup(u => u.LoggerType).Returns("warning");
        loggerMock.Setup(u => u.LoggerPriority).Returns(10);

        // Act: Se asigna una prioridad de 100 y se consulta el comportamiento del mock.
        loggerMock.Object.LoggerPriority = 100;

        // Assert: La prioridad leída sigue siendo 10 porque su getter está configurado explícitamente. También se comprueba el tipo del registro.
        Assert.Multiple(() =>
        {
            Assert.Equal("warning", loggerMock.Object.LoggerType);
            Assert.Equal(10, loggerMock.Object.LoggerPriority);
        });

        // Arrange: Se configura un callback que concatena el argumento recibido al texto inicial.
        var tempText = "jose";
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

        // Act: Se llama al método con el texto que debe añadirse.
        loggerMock.Object.LogDatabase("luis"); // El callback concatena 'jose' y 'luis'.

        // Assert: El texto final demuestra que Moq pasó el argumento al callback.
        Assert.Equal("joseluis", tempText);

        // Arrange: Se sustituye el callback anterior por otro que incrementa un contador.
        var counter = 5;
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => counter++);

        // Act: Se invoca otra vez el método para activar el nuevo callback.
        loggerMock.Object.LogDatabase("luis");

        // Assert: El contador aumenta en una unidad por la llamada.
        Assert.Equal(6, counter);
    }

    [Fact]
    public void BankAccountLoggerVerifyExample()
    {
        // Arrange: Se crea una cuenta con un mock que registra las invocaciones.
        var loggerMock = new Mock<IGeneralLogger>();

        var bankAccount = new BankAccount(loggerMock.Object);

        // Act: Se realiza un depósito para activar los mensajes y el acceso a la prioridad.
        bankAccount.Deposit(100);

        // Assert: Se verifican el saldo y la secuencia completa: primero los tres mensajes, después la escritura y la lectura de la prioridad.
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
