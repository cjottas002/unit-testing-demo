using System.Collections.Generic;
using System;
using UnitTestingDemo.Library.Operations;

namespace UnitTestingDemo.NUnit.FrameworkFeatures;

/// <summary>
/// Los atributos solo admiten constantes. Cuando los datos son listas u objetos, o hay que calcularlos,
/// se toman de un miembro estático con [TestCaseSource].
/// </summary>
[TestFixture]
public class DataSourceNUnitTest
{
    public static IEnumerable<TestCaseData> OddNumberCases()
    {
        // SetArgDisplayNames da a cada caso un nombre legible en el informe.
        yield return new TestCaseData(5, 10, new[] { 5, 7, 9 }).SetArgDisplayNames("positive range");
        yield return new TestCaseData(-3, 1, new[] { -3, -1, 1 }).SetArgDisplayNames("negative to positive");
        yield return new TestCaseData(4, 4, Array.Empty<int>()).SetArgDisplayNames("single even number");
        yield return new TestCaseData(10, 5, Array.Empty<int>()).SetArgDisplayNames("reversed range");
    }

    [TestCaseSource(nameof(OddNumberCases))]
    public void GetOddNumbersListReturnsExpectedNumbers(int min, int max, int[] expected)
    {
        // Arrange: El origen de datos proporciona el intervalo y el resultado esperado.

        // Act: Se piden los impares del intervalo.
        var result = Operation.GetOddNumbersList(min, max);

        // Assert: Se obtienen exactamente los esperados, en orden.
        Assert.That(result, Is.EqualTo(expected));
    }
}
