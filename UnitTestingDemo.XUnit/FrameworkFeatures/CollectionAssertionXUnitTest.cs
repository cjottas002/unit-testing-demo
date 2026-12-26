using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.XUnit.FrameworkFeatures;

/// <summary>
/// Aserciones para colecciones que no dependen de comparar la lista completa en orden.
/// </summary>
public class CollectionAssertionXUnitTest
{
    private readonly List<int> _oddNumbers = Operation.GetOddNumbersList(5, 10);

    [Fact]
    public void HasTheSameElementsInAnyOrder()
    {
        // Assert: Se comparan los elementos sin tener en cuenta el orden.
        Assert.Equivalent(new[] { 9, 5, 7 }, _oddNumbers, strict: true);
    }

    [Fact]
    public void AllElementsMeetACondition()
    {
        // Assert: Assert.All comprueba todos los elementos e informa de cada uno que falla.
        Assert.All(_oddNumbers, number => Assert.False(Operation.IsEvenValue(number)));
    }

    [Fact]
    public void HasNoDuplicates()
    {
        // Assert: Ningún elemento se repite.
        Assert.Distinct(_oddNumbers);
    }
}
