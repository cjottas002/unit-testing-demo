using UnitTestingDemo.Library.Clients;
using UnitTestingDemo.Library.Logging;
using Moq;

namespace UnitTestingDemo.NUnit.Logging;

[TestFixture]
public class GeneralLoggerMoqNUnitTest
{
    [Test]
    public void ReturnsCalculatesResultFromArgument()
    {
        // Arrange: Se configura el mock para devolver en minúsculas cualquier texto que reciba.
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.MessageWithReturnStr(It.IsAny<string>())).Returns<string>(str => str.ToLowerInvariant());

        // Act: Se le envía un texto con mayúsculas y minúsculas mezcladas.
        var result = loggerMock.Object.MessageWithReturnStr("helLO WOrld");

        // Assert: La respuesta en minúsculas confirma que Moq calculó el retorno a partir del argumento.
        Assert.That(result, Is.EqualTo("hello world"));
    }

    [Test]
    public void SetupOutParameterAssignsConfiguredValue()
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
    public void SetupRefParameterMatchesOnlyConfiguredReference()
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
    public void SetupPropertyGetterOverridesAssignedValue()
    {
        // Arrange: SetupAllProperties hace que las propiedades recuerden el valor asignado, salvo la prioridad, cuyo getter se configura aparte.
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.SetupAllProperties();
        loggerMock.Setup(u => u.LoggerPriority).Returns(10);

        // Act: Se asignan valores a ambas propiedades.
        loggerMock.Object.LoggerType = "warning";
        loggerMock.Object.LoggerPriority = 100;

        // Assert: El tipo recuerda lo asignado y la prioridad sigue siendo 10 porque su getter está configurado explícitamente.
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(loggerMock.Object.LoggerType, Is.EqualTo("warning"));
        Assert.That(loggerMock.Object.LoggerPriority, Is.EqualTo(10));
    }

    [Test]
    public void CallbackReceivesCallArgument()
    {
        // Arrange: Se configura un callback que concatena el argumento recibido al texto inicial.
        var loggerMock = new Mock<IGeneralLogger>();
        var tempText = "jose";
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

        // Act: Se llama al método con el texto que debe añadirse.
        loggerMock.Object.LogDatabase("luis");

        // Assert: El texto final demuestra que Moq pasó el argumento al callback.
        Assert.That(tempText, Is.EqualTo("joseluis"));
    }

    [Test]
    public void SetupAgainReplacesPreviousCallback()
    {
        // Arrange: Se configuran dos callbacks seguidos para el mismo método, cada uno con su contador.
        var loggerMock = new Mock<IGeneralLogger>();
        var replacedCounter = 0;
        var activeCounter = 0;
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => replacedCounter++);
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback(() => activeCounter++);

        // Act: Se invoca el método una vez.
        loggerMock.Object.LogDatabase("luis");

        // Assert: Solo se ejecuta el último callback configurado.
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(replacedCounter, Is.EqualTo(0));
        Assert.That(activeCounter, Is.EqualTo(1));
    }
}
