using UnitTestingDemo.Library.Clients;
using UnitTestingDemo.Library.Logging;
using Moq;

namespace UnitTestingDemo.MsTest.Logging;

[TestClass]
public class GeneralLoggerMoqMsTest
{
    [TestMethod]
    public void ReturnsCalculatesResultFromArgument()
    {
        // Arrange: Se configura el mock para devolver en minúsculas cualquier texto que reciba.
        var loggerMock = new Mock<IGeneralLogger>();
        loggerMock.Setup(u => u.MessageWithReturnStr(It.IsAny<string>())).Returns<string>(str => str.ToLowerInvariant());

        // Act: Se le envía un texto con mayúsculas y minúsculas mezcladas.
        var result = loggerMock.Object.MessageWithReturnStr("helLO WOrld");

        // Assert: La respuesta en minúsculas confirma que Moq calculó el retorno a partir del argumento.
        Assert.AreEqual("hello world", result);
    }

    [TestMethod]
    public void SetupOutParameterAssignsConfiguredValue()
    {
        // Arrange: Se configura el mock para asignar el texto esperado al parámetro out y devolver true.
        var loggerMock = new Mock<IGeneralLogger>();
        var testText = "hello";

        loggerMock.Setup(u => u.MessageWithOutParameterReturnBoolean(It.IsAny<string>(), out testText)).Returns(true);

        // Act: Se invoca el método con una entrada distinta y se captura su salida.
        var result = loggerMock.Object.MessageWithOutParameterReturnBoolean("Jose", out var outParameter);

        // Assert: Se verifican por separado el retorno booleano y el texto escrito en out.
        Assert.IsTrue(result);
        Assert.AreEqual(testText, outParameter);
    }

    [TestMethod]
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
        Assert.IsTrue(matched);
        Assert.IsFalse(unmatched);
    }

    [TestMethod]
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
        Assert.AreEqual("warning", loggerMock.Object.LoggerType);
        Assert.AreEqual(10, loggerMock.Object.LoggerPriority);
    }

    [TestMethod]
    public void CallbackReceivesCallArgument()
    {
        // Arrange: Se configura un callback que concatena el argumento recibido al texto inicial.
        var loggerMock = new Mock<IGeneralLogger>();
        var tempText = "jose";
        loggerMock.Setup(u => u.LogDatabase(It.IsAny<string>())).Returns(true).Callback((string parameter) => tempText += parameter);

        // Act: Se llama al método con el texto que debe añadirse.
        loggerMock.Object.LogDatabase("luis");

        // Assert: El texto final demuestra que Moq pasó el argumento al callback.
        Assert.AreEqual("joseluis", tempText);
    }

    [TestMethod]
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
        Assert.AreEqual(0, replacedCounter);
        Assert.AreEqual(1, activeCounter);
    }
}
