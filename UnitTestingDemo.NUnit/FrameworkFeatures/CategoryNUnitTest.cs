using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.NUnit.FrameworkFeatures;

/// <summary>
/// Las categorías permiten ejecutar solo una parte de las pruebas:
/// dotnet test --filter "TestCategory=Fast"
/// </summary>
[TestFixture]
public class CategoryNUnitTest
{
    [Test]
    [Category("Fast")]
    public void AddNumbersReturnsTheSum()
    {
        // Arrange: Se eligen dos enteros cuya suma se conoce de antemano.

        // Act: Se suman.
        var result = Operation.AddNumbers(50, 69);

        // Assert: El resultado exacto debe ser 119.
        Assert.That(result, Is.EqualTo(119));
    }

    [Test]
    [Category("Slow")]
    public void GetOddNumbersListLargeRangeReturnsHalfOfIt()
    {
        // Arrange: Se usa un intervalo de un millón de números, más costoso que el resto de pruebas.

        // Act: Se piden sus impares.
        var result = Operation.GetOddNumbersList(1, 1_000_000);

        // Assert: Son la mitad.
        Assert.That(result, Has.Count.EqualTo(500_000));
    }
}
