using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.MsTest.FrameworkFeatures;

/// <summary>
/// Aserciones para colecciones que no dependen de comparar la lista completa en orden.
/// </summary>
[TestClass]
public class CollectionAssertionMsTest
{
    private readonly List<int> _oddNumbers = Operation.GetOddNumbersList(5, 10);

    [TestMethod]
    public void HasTheSameElementsInAnyOrder()
    {
        // Assert: Se comparan los elementos sin tener en cuenta el orden.
        CollectionAssert.AreEquivalent(new[] { 9, 5, 7 }, _oddNumbers);
    }

    [TestMethod]
    public void AllElementsMeetACondition()
    {
        // Assert: MSTest no indica qué elemento falla; los otros dos frameworks sí.
        Assert.IsTrue(_oddNumbers.All(number => !Operation.IsEvenValue(number)));
    }

    [TestMethod]
    public void HasNoDuplicates()
    {
        // Assert: Ningún elemento se repite.
        CollectionAssert.AllItemsAreUnique(_oddNumbers);
    }
}
