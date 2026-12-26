using UnitTestingDemo.Library.Logging;

namespace UnitTestingDemo.XUnit.Logging;

public class GeneralLoggerXUnitTest
{
    [Fact]
    public void MessageWithReturnStrReturnsLowercaseMessage()
    {
        // Arrange: Se crea el registrador real para comprobar su implementación.
        var logger = new GeneralLogger();

        // Act: Se registra un texto que mezcla mayúsculas y minúsculas.
        var result = logger.MessageWithReturnStr("helLO WOrld");

        // Assert: El texto devuelto está íntegramente en minúsculas.
        Assert.Equal("hello world", result);
    }
}
