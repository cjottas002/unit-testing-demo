using UnitTestingDemo.Library.Accounts;
using UnitTestingDemo.Library.Clients;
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
    [TestCase(200, 100)]
    [TestCase(200, 150)]
    public void WithdrawWithSufficientBalanceReturnsTrue(int balance, int withdrawal)
    {
        // Arrange: Se carga el saldo inicial y se configura el registrador para confirmar un saldo positivo.
        var loggerMock = new Mock<IGeneralLogger>();
        var remainingBalance = balance - withdrawal;
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(remainingBalance)).Returns(true);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act: Se retira el importe indicado por el caso parametrizado.
        var result = bankAccount.Withdraw(withdrawal);

        // Assert: El retiro se confirma y el saldo coincide con el inicial menos el importe retirado.
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(remainingBalance));
    }

    [Test]
    [TestCase(200, 300)]
    public void WithdrawWithInsufficientBalanceReturnsFalse(int balance, int withdrawal)
    {
        // Arrange: Se carga un saldo menor que el importe solicitado y se configura el resultado del registro.
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.LogBalanceAfterWithdrawal(balance - withdrawal)).Returns(false);

        var bankAccount = new BankAccount(loggerMock.Object);
        bankAccount.Deposit(balance);

        // Act: Se intenta retirar más de lo que hay en la cuenta.
        var result = bankAccount.Withdraw(withdrawal);

        // Assert: El intento se rechaza, el saldo queda intacto y el registrador recibe el resultado calculado.
        loggerMock.Verify(u => u.LogBalanceAfterWithdrawal(balance - withdrawal), Times.Once);
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(balance));
    }

    [Test]
    public void BankAccountGeneralLoggerLogMockingReturnsTrue()
    {
        // Arrange: Se configura el mock para devolver en minúsculas cualquier texto que reciba.
        var loggerMock = new Mock<IGeneralLogger>();
        const string testText = "hello world";

        loggerMock.Setup(u => u.MessageWithReturnStr(It.IsAny<string>())).Returns<string>(str => str.ToLowerInvariant());

        // Act: Se le envía un texto con mayúsculas y minúsculas mezcladas.
        var result = loggerMock.Object.MessageWithReturnStr("helLO WOrld");

        // Assert: La respuesta en minúsculas confirma que Moq calculó el retorno a partir del argumento.
        Assert.That(result, Is.EqualTo(testText));
    }

    [Test]
    public void BankAccountGeneralLoggerLogMockingOutputReturnsTrue()
    {
        // Arrange: Se configura el mock para asignar el texto esperado al parámetro out y devolver true.
        var loggerMock = new Mock<IGeneralLogger>();
        var testText = "hello";

        loggerMock.Setup(u => u.MessageWithOutParameterReturnBoolean(It.IsAny<string>(), out testText)).Returns(true);

        // Act: Se invoca el método con una entrada distinta y se captura su salida.
        var result = loggerMock.Object.MessageWithOutParameterReturnBoolean("Jose", out var outParameter);

        // Assert: Se verifican por separado el retorno booleano y el texto escrito en out.
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(outParameter, Is.EqualTo(testText));
    }

    [Test]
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
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(matched, Is.True);
        Assert.That(unmatched, Is.False);
    }

    [Test]
    public void BankAccountGeneralLoggerLogMockingPropertyPriorityTypeReturnsTrue()
    {
        // Arrange: Se configura el mock para controlar qué valores devuelven las propiedades.
        var loggerMock = new Mock<IGeneralLogger>();
        // SetupAllProperties hace que las propiedades del mock recuerden el valor asignado.
        loggerMock.SetupAllProperties();

        loggerMock.Setup(u => u.LoggerPriority).Returns(10);

        // Act: Se asigna una prioridad de 100 y se consulta el comportamiento del mock.
        loggerMock.Object.LoggerType = "warning";
        loggerMock.Object.LoggerPriority = 100;

        // Assert: La prioridad leída sigue siendo 10 porque su getter está configurado explícitamente. También se comprueba el tipo del registro.
        using (Assert.EnterMultipleScope())
        {
            Assert.That(loggerMock.Object.LoggerType, Is.EqualTo("warning"));
            Assert.That(loggerMock.Object.LoggerPriority, Is.EqualTo(10));
        }

        // Arrange: Se configura un callback que concatena el argumento recibido al texto inicial.
        var tempText = "jose";
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

        // Act: Se llama al método con el texto que debe añadirse.
        loggerMock.Object.LogDatabase("luis"); // El callback concatena 'jose' y 'luis'.

        // Assert: El texto final demuestra que Moq pasó el argumento al callback.
        Assert.That(tempText, Is.EqualTo("joseluis"));

        // Arrange: Se sustituye el callback anterior por otro que incrementa un contador.
        var counter = 5;
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => counter++);

        // Act: Se invoca otra vez el método para activar el nuevo callback.
        loggerMock.Object.LogDatabase("luis");

        // Assert: El contador aumenta en una unidad por la llamada.
        Assert.That(counter, Is.EqualTo(6));
    }

    [Test]
    public void BankAccountLoggerVerifyExample()
    {
        // Arrange: Se crea una cuenta con un mock que registra las invocaciones.
        var loggerMock = new Mock<IGeneralLogger>();

        var bankAccount = new BankAccount(loggerMock.Object);

        // Act: Se realiza un depósito para activar los mensajes y el acceso a la prioridad.
        bankAccount.Deposit(100);

        // Assert: Se verifican el saldo, las tres llamadas a Message y la escritura y lectura de la prioridad.
        Assert.That(bankAccount.GetBalance(), Is.EqualTo(100));

        // Verify comprueba cuántas veces se invocó Message.
        loggerMock.Verify(u => u.Message(It.IsAny<string>()), Times.Exactly(3));
        loggerMock.Verify(u => u.Message("localhost.com"), Times.AtLeastOnce);
        loggerMock.VerifySet(u => u.LoggerPriority = 100, Times.Once);
        loggerMock.VerifyGet(u => u.LoggerPriority, Times.Once);
    }
}
