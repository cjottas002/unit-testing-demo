using UnitTestingDemo.Library.Operations;
using Xunit;

namespace UnitTestingDemo.XUnit.Operations;

public class OperationXUnitTest
{
    [Fact]
    public void AddNumbersReturnsTheSum()
    {
        // Arrange: Se eligen dos enteros positivos cuya suma se conoce de antemano.
        const int number1Test = 50;
        const int number2Test = 69;

        // Act: Se suman ambos valores con AddNumbers.
        var result = Operation.AddNumbers(number1Test, number2Test);

        // Assert: El resultado exacto debe ser 119.
        Assert.Equal(119, result);
    }

    [Theory]
    [InlineData(3, false)]
    [InlineData(5, false)]
    [InlineData(7, false)]
    public void IsEvenValueInputOddNumberReturnFalse(int oddNumber, bool expectedResult)
    {
        // Arrange: Los atributos de la prueba proporcionan varios enteros impares.

        // Act: Se consulta la paridad de cada valor.
        var result = Operation.IsEvenValue(oddNumber);

        // Assert: Los números impares deben devolver false.
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(20)]
    public void IsEvenValueInputEvenNumberReturnTrue(int evenNumber)
    {
        // Arrange: Los atributos de la prueba proporcionan varios enteros pares.

        // Act: Se consulta la paridad de cada valor.
        var isEven = Operation.IsEvenValue(evenNumber);

        // Assert: Los números pares deben devolver true.
        Assert.True(isEven);
    }

    [Theory]
    [InlineData(2.2, 1.2)]
    [InlineData(2.23, 1.24)]
    public void AddDecimalsReturnsTheSum(double decimal1Test, double decimal2Test)
    {
        // Arrange: Cada caso proporciona una pareja de números con parte fraccionaria.

        // Act: Se suman los dos números con AddDecimals.
        var result = Operation.AddDecimals(decimal1Test, decimal2Test);

        // Assert: xUnit compara la suma con 3,4 tras redondear ambos valores a cero decimales.
        // El tercer argumento indica que ambos valores se comparan redondeados a cero decimales.
        Assert.Equal(3.4, result, 0);
    }

    [Fact]
    public void GetOddNumbersListReturnsOddNumbersInOrder()
    {
        // Arrange: Se fija la secuencia esperada para el intervalo de 5 a 10, con extremos de paridad distinta.
        int[] expectedOddNumbers = [5, 7, 9];

        // Act: Se pide la lista de impares del intervalo.
        var results = Operation.GetOddNumbersList(5, 10);

        // Assert: La lista contiene exactamente 5, 7 y 9 en ese orden. El extremo impar de entrada sí se incluye.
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
        // Arrange: Se escogen dos intervalos con resultados distintos para detectar si comparten la misma lista.

        // Act: Se consultan los dos intervalos y se conserva la referencia al primer resultado.
        var firstResult = Operation.GetOddNumbersList(1, 3);

        var secondResult = Operation.GetOddNumbersList(4, 5);

        // Assert: La segunda llamada devuelve su propia lista y la primera conserva sus elementos.
        Assert.Equal([1, 3], firstResult);
        Assert.Equal([5], secondResult);
    }

    [Fact]
    public void GetOddNumbersListMaximumIntegerIncludesUpperBound()
    {
        // Arrange: Se toma un intervalo corto cuyo extremo superior es el mayor entero representable.

        // Act: Se enumeran los dos últimos valores de int.
        var result = Operation.GetOddNumbersList(int.MaxValue - 1, int.MaxValue);

        // Assert: La enumeración termina y devuelve int.MaxValue, que es impar.
        Assert.Equal([int.MaxValue], result);
    }
}
