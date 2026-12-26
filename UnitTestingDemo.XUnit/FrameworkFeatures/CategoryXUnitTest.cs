using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.XUnit.FrameworkFeatures;

/// <summary>
/// Las categorías permiten ejecutar solo una parte de las pruebas:
/// dotnet test --filter "Category=Fast"
/// xUnit usa pares de clave y valor, así que admite otras clasificaciones además de Category.
/// </summary>
public class CategoryXUnitTest
{
    [Fact]
    [Trait("Category", "Fast")]
    public void AddNumbersReturnsTheSum()
    {
        // Arrange: Se eligen dos enteros cuya suma se conoce de antemano.

        // Act: Se suman.
        var result = Operation.AddNumbers(50, 69);

        // Assert: El resultado exacto debe ser 119.
        Assert.Equal(119, result);
    }

    [Fact]
    [Trait("Category", "Slow")]
    public void GetOddNumbersListLargeRangeReturnsHalfOfIt()
    {
        // Arrange: Se usa un intervalo de un millón de números, más costoso que el resto de pruebas.

        // Act: Se piden sus impares.
        var result = Operation.GetOddNumbersList(1, 1_000_000);

        // Assert: Son la mitad.
        Assert.Equal(500_000, result.Count);
    }
}
