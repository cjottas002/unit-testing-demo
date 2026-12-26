using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.XUnit.FrameworkFeatures;

/// <summary>
/// Los atributos solo admiten constantes. Cuando los datos son listas u objetos, o hay que calcularlos,
/// se toman de un miembro estático con [MemberData].
/// </summary>
public class DataSourceXUnitTest
{
    // TheoryData comprueba al compilar que los datos coinciden con los parámetros de la prueba.
    public static TheoryData<int, int, int[]> OddNumberCases => new()
    {
        { 5, 10, [5, 7, 9] },
        { -3, 1, [-3, -1, 1] },
        { 4, 4, [] },
        { 10, 5, [] }
    };

    [Theory]
    [MemberData(nameof(OddNumberCases))]
    public void GetOddNumbersListReturnsExpectedNumbers(int min, int max, int[] expected)
    {
        // Arrange: El origen de datos proporciona el intervalo y el resultado esperado.

        // Act: Se piden los impares del intervalo.
        var result = Operation.GetOddNumbersList(min, max);

        // Assert: Se obtienen exactamente los esperados, en orden.
        Assert.Equal(expected, result);
    }
}
