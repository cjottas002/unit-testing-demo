using DemoLibrary.Operations;

namespace DemoLibrary.NUnit.Operations;

[TestFixture]
public class OperationNUnitTest
{
    [Test]
    public void AddNumbersReturnsTheSum()
    {
        // Arrange
        const int number1Test = 50;
        const int number2Test = 69;

        // Act
        var result = Operation.AddNumbers(number1Test, number2Test);

        // Assert
        Assert.That(result, Is.EqualTo(119));
    }

    [Test]
    [TestCase(3, ExpectedResult = false)]
    [TestCase(5, ExpectedResult = false)]
    [TestCase(7, ExpectedResult = false)]
    public bool IsEvenValueInputOddNumberReturnFalse(int oddNumber)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var result = Operation.IsEvenValue(oddNumber);

        // Assert: NUnit compara el valor devuelto con ExpectedResult.
        return result;
    }

    [Test]
    [TestCase(4)]
    [TestCase(6)]
    [TestCase(20)]
    public void IsEvenValueInputEvenNumberReturnTrue(int evenNumber)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var isEven = Operation.IsEvenValue(evenNumber);

        // Assert
        Assert.That(isEven, Is.True);
    }

    [Test]
    [TestCase(2.2, 1.2)]
    [TestCase(2.23, 1.24)]
    public void AddDecimalsReturnsTheSum(double decimal1Test, double decimal2Test)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var result = Operation.AddDecimals(decimal1Test, decimal2Test);

        // Assert
        // Se acepta una diferencia de hasta 0,1 respecto a 3,4.
        Assert.That(result, Is.EqualTo(3.4).Within(0.1));
    }

    [Test]
    public void GetOddNumbersListReturnsOddNumbersInOrder()
    {
        // Arrange
        int[] expectedOddNumbers = [5, 7, 9];

        // Act
        var results = Operation.GetOddNumbersList(5, 10);

        // Assert
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(results, Is.EquivalentTo(expectedOddNumbers));
        Assert.That(results, Is.EqualTo(expectedOddNumbers));
        Assert.That(results, Does.Contain(5));
        Assert.That(results, Is.Not.Empty);
        Assert.That(results, Has.Count.EqualTo(3));
        Assert.That(results, Has.No.Member(100));
        Assert.That(results, Is.Ordered.Ascending);
    }
}
