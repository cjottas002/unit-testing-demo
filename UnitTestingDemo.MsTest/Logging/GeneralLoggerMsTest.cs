using UnitTestingDemo.Library.Logging;

namespace UnitTestingDemo.MsTest.Logging;

[TestClass]
public class GeneralLoggerMsTest
{
    [TestMethod]
    public void MessageWithReturnStrReturnsLowercaseMessage()
    {
        // Arrange: Se crea el registrador real para comprobar su implementación.
        var logger = new GeneralLogger();

        // Act: Se registra un texto que mezcla mayúsculas y minúsculas.
        var result = logger.MessageWithReturnStr("helLO WOrld");

        // Assert: El texto devuelto está íntegramente en minúsculas.
        Assert.AreEqual("hello world", result);
    }
}
