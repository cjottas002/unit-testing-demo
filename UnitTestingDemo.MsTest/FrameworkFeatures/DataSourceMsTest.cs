using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.MsTest.FrameworkFeatures;

/// <summary>
/// Los atributos solo admiten constantes. Cuando los datos son listas u objetos, o hay que calcularlos,
/// se toman de un miembro estático con [DynamicData].
/// </summary>
[TestClass]
public class DataSourceMsTest
{
    public static IEnumerable<(int Min, int Max, int[] Expected)> OddNumberCases()
    {
        yield return (5, 10, [5, 7, 9]);
        yield return (-3, 1, [-3, -1, 1]);
        yield return (4, 4, []);
        yield return (10, 5, []);
    }

    [TestMethod]
    [DynamicData(nameof(OddNumberCases))]
    public void GetOddNumbersListReturnsExpectedNumbers(int min, int max, int[] expected)
    {
        // Arrange: El origen de datos proporciona el intervalo y el resultado esperado.

        // Act: Se piden los impares del intervalo.
        var result = Operation.GetOddNumbersList(min, max);

        // Assert: Se obtienen exactamente los esperados, en orden.
        Assert.AreSequenceEqual(expected, result);
    }
}
