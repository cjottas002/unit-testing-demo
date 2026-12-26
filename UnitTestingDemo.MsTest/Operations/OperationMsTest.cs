using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.MsTest.Operations;

[TestClass]
public class OperationMsTest
{

    [TestMethod]
    public void AddNumbersReturnsTheSum()
    {
        // Arrange: Se eligen dos enteros positivos cuya suma se conoce de antemano.
        const int number1Test = 50;
        const int number2Test = 69;

        // Act: Se suman ambos valores con AddNumbers.
        var result = Operation.AddNumbers(number1Test, number2Test);

        // Assert: El resultado exacto debe ser 119.
        Assert.AreEqual(119, result);
    }

    [TestMethod]
    [DataRow(3)]
    [DataRow(5)]
    [DataRow(7)]
    public void IsEvenValueInputOddNumberReturnFalse(int oddNumber)
    {
        // Arrange: Los atributos de la prueba proporcionan varios enteros impares.

        // Act: Se consulta la paridad de cada valor.
        var result = Operation.IsEvenValue(oddNumber);

        // Assert: Los números impares deben devolver false.
        Assert.IsFalse(result);
    }

    [TestMethod]
    [DataRow(4)]
    [DataRow(6)]
    [DataRow(20)]
    public void IsEvenValueInputEvenNumberReturnTrue(int evenNumber)
    {
        // Arrange: Los atributos de la prueba proporcionan varios enteros pares.

        // Act: Se consulta la paridad de cada valor.
        var isEven = Operation.IsEvenValue(evenNumber);

        // Assert: Los números pares deben devolver true.
        Assert.IsTrue(isEven);
    }

    [TestMethod]
    [DataRow(2.2, 1.2)]
    [DataRow(2.23, 1.24)]
    public void AddDecimalsReturnsTheSum(double decimal1Test, double decimal2Test)
    {
        // Arrange: Cada caso proporciona una pareja de números con parte fraccionaria.

        // Act: Se suman los dos números con AddDecimals.
        var result = Operation.AddDecimals(decimal1Test, decimal2Test);

        // Assert: La suma debe quedar suficientemente cerca de 3,4 con la tolerancia de 0,1.
        // Se acepta una diferencia de hasta 0,1 respecto a 3,4.
        Assert.AreEqual(3.4, result, 0.1);
    }

    [TestMethod]
    public void GetOddNumbersListReturnsOddNumbersInOrder()
    {
        // Arrange: Se fija la secuencia esperada para el intervalo de 5 a 10, con extremos de paridad distinta.
        int[] expectedOddNumbers = [5, 7, 9];

        // Act: Se pide la lista de impares del intervalo.
        var results = Operation.GetOddNumbersList(5, 10);

        // Assert: La lista contiene exactamente 5, 7 y 9 en ese orden. El extremo impar de entrada sí se incluye.
        Assert.AreSequenceEqual(expectedOddNumbers, results);
        Assert.Contains(5, results);
        Assert.IsNotEmpty(results);
        Assert.HasCount(3, results);
        Assert.DoesNotContain(100, results);
    }
}
