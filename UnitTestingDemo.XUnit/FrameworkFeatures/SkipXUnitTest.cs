namespace UnitTestingDemo.XUnit.FrameworkFeatures;

/// <summary>
/// Skip salta la prueba siempre y Assert.SkipUnless, disponible desde xUnit v3, según una condición.
/// </summary>
public class SkipXUnitTest
{
    [Fact(Skip = "Pending: transfers between accounts are not implemented")]
    public void PendingFeature()
    {
        // El motivo aparece en el informe. Una prueba saltada debe ser temporal: no protege nada.
        Assert.Fail("This test must not run while it is skipped");
    }

    [Fact]
    public void PathSeparatorOnWindowsIsBackslash()
    {
        // Arrange: La condición se comprueba al ejecutar la prueba. En otros sistemas se salta en lugar de fallar.
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only applies to Windows");

        // Act: Se consulta el separador de rutas del sistema.
        var separator = Path.DirectorySeparatorChar;

        // Assert: Windows usa la barra invertida.
        Assert.Equal('\\', separator);
    }
}
