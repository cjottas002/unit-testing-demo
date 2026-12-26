using DemoLibrary.Operations;
using Xunit;

namespace DemoLibrary.xUnit.Operations;

public class OperationXUnitTest
{
    [Fact]
    public void AddNumbersReturnsTheSum()
    {
        // Arrange
        const int number1Test = 50;
        const int number2Test = 69;

        // Act
        var result = Operation.AddNumbers(number1Test, number2Test);

        // Assert
        Assert.Equal(119, result);
    }

    [Theory]
    [InlineData(3, false)]
    [InlineData(5, false)]
    [InlineData(7, false)]
    public void IsEvenValueInputOddNumberReturnFalse(int oddNumber, bool expectedResult)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var result = Operation.IsEvenValue(oddNumber);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(20)]
    public void IsEvenValueInputEvenNumberReturnTrue(int evenNumber)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var isEven = Operation.IsEvenValue(evenNumber);

        // Assert
        Assert.True(isEven);
    }

    [Theory]
    [InlineData(2.2, 1.2)]
    [InlineData(2.23, 1.24)]
    public void AddDecimalsReturnsTheSum(double decimal1Test, double decimal2Test)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var result = Operation.AddDecimals(decimal1Test, decimal2Test);

        // Assert
        // El tercer argumento indica que ambos valores se comparan redondeados a cero decimales.
        Assert.Equal(3.4, result, 0);
    }

    [Fact]
    public void GetOddNumbersListReturnsOddNumbersInOrder()
    {
        // Arrange
        int[] expectedOddNumbers = [5, 7, 9];

        // Act
        var results = Operation.GetOddNumbersList(5, 10);

        // Assert
        Assert.Equal(expectedOddNumbers, results);
        Assert.Contains(5, results);
        Assert.NotEmpty(results);
        Assert.Equal(3, results.Count);
        Assert.DoesNotContain(100, results);
        Assert.Equal(results.OrderBy(u => u), results);
    }

    [Fact]
    public void GetOddNumbersListRepeatedCallsReturnIndependentResults()
    {
        // Arrange: Se usan dos rangos distintos.

        // Act
        var firstResult = Operation.GetOddNumbersList(1, 3);

        var secondResult = Operation.GetOddNumbersList(4, 5);

        // Assert
        Assert.Equal([1, 3], firstResult);
        Assert.Equal([5], secondResult);
    }

    [Fact]
    public void GetOddNumbersListMaximumIntegerIncludesUpperBound()
    {
        // Arrange: El rango termina en int.MaxValue.

        // Act
        var result = Operation.GetOddNumbersList(int.MaxValue - 1, int.MaxValue);

        // Assert
        Assert.Equal([int.MaxValue], result);
    }
}
