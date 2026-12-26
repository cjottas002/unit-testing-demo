using DemoLibrary.Operations;

namespace DemoLibrary.MsTest.Operations;

[TestClass]
public class OperationMsTest
{

    [TestMethod]
    public void AddNumbersReturnsTheSum()
    {
        // Arrange
        const int number1Test = 50;
        const int number2Test = 69;

        // Act
        var result = Operation.AddNumbers(number1Test, number2Test);

        // Assert
        Assert.AreEqual(119, result);
    }

    [TestMethod]
    [DataRow(3)]
    [DataRow(5)]
    [DataRow(7)]
    public void IsEvenValueInputOddNumberReturnFalse(int oddNumber)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var result = Operation.IsEvenValue(oddNumber);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    [DataRow(4)]
    [DataRow(6)]
    [DataRow(20)]
    public void IsEvenValueInputEvenNumberReturnTrue(int evenNumber)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var isEven = Operation.IsEvenValue(evenNumber);

        // Assert
        Assert.IsTrue(isEven);
    }

    [TestMethod]
    [DataRow(2.2, 1.2)]
    [DataRow(2.23, 1.24)]
    public void AddDecimalsReturnsTheSum(double decimal1Test, double decimal2Test)
    {
        // Arrange: Los datos del caso se declaran en los atributos de la prueba.

        // Act
        var result = Operation.AddDecimals(decimal1Test, decimal2Test);

        // Assert
        // Se acepta una diferencia de hasta 0,1 respecto a 3,4.
        Assert.AreEqual(3.4, result, 0.1);
    }

    [TestMethod]
    public void GetOddNumbersListReturnsOddNumbersInOrder()
    {
        // Arrange
        int[] expectedOddNumbers = [5, 7, 9];

        // Act
        var results = Operation.GetOddNumbersList(5, 10);

        // Assert
        Assert.AreSequenceEqual(expectedOddNumbers, results);
        Assert.Contains(5, results);
        Assert.IsNotEmpty(results);
        Assert.HasCount(3, results);
        Assert.DoesNotContain(100, results);
    }
}
