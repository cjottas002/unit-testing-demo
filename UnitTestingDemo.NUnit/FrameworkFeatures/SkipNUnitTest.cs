using System;
using System.IO;

namespace UnitTestingDemo.NUnit.FrameworkFeatures;

/// <summary>
/// [Ignore] salta la prueba siempre y Assert.Ignore, según una condición.
/// Assume.That es parecido, pero deja la prueba como inconclusa y dotnet test no la incluye en el resumen.
/// </summary>
[TestFixture]
public class SkipNUnitTest
{
    [Test]
    [Ignore("Pending: transfers between accounts are not implemented")]
    public void PendingFeature()
    {
        // El motivo aparece en el informe. Una prueba saltada debe ser temporal: no protege nada.
        Assert.Fail("This test must not run while it is skipped");
    }

    [Test]
    public void PathSeparatorOnWindowsIsBackslash()
    {
        // Arrange: La condición se comprueba al ejecutar la prueba. En otros sistemas se salta en lugar de fallar.
        if (!OperatingSystem.IsWindows())
        {
            Assert.Ignore("Only applies to Windows");
        }

        // Act: Se consulta el separador de rutas del sistema.
        var separator = Path.DirectorySeparatorChar;

        // Assert: Windows usa la barra invertida.
        Assert.That(separator, Is.EqualTo('\\'));
    }
}
