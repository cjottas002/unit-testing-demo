using System.Collections.Generic;
using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.NUnit.FrameworkFeatures;

/// <summary>
/// Aserciones para colecciones que no dependen de comparar la lista completa en orden.
/// </summary>
[TestFixture]
public class CollectionAssertionNUnitTest
{
    private readonly List<int> _oddNumbers = Operation.GetOddNumbersList(5, 10);

    [Test]
    public void HasTheSameElementsInAnyOrder()
    {
        // Assert: Se comparan los elementos sin tener en cuenta el orden.
        Assert.That(_oddNumbers, Is.EquivalentTo(new[] { 9, 5, 7 }));
    }

    [Test]
    public void AllElementsMeetACondition()
    {
        // Assert: Si falla, el mensaje muestra el elemento que no cumple.
        Assert.That(_oddNumbers, Has.All.Matches<int>(number => !Operation.IsEvenValue(number)));
    }

    [Test]
    public void HasNoDuplicates()
    {
        // Assert: Ningún elemento se repite.
        Assert.That(_oddNumbers, Is.Unique);
    }
}
