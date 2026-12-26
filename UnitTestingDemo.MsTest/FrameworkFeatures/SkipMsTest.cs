namespace UnitTestingDemo.MsTest.FrameworkFeatures;

/// <summary>
/// [Ignore] salta la prueba siempre y Assert.Inconclusive, según una condición.
/// </summary>
[TestClass]
public class SkipMsTest
{
    [TestMethod]
    [Ignore("Pending: transfers between accounts are not implemented")]
    public void PendingFeature()
    {
        // El motivo aparece en el informe. Una prueba saltada debe ser temporal: no protege nada.
        Assert.Fail("This test must not run while it is skipped");
    }

    [TestMethod]
    public void PathSeparatorOnWindowsIsBackslash()
    {
        // Arrange: La condición se comprueba al ejecutar la prueba. En otros sistemas se salta en lugar de fallar.
        if (!OperatingSystem.IsWindows())
        {
            Assert.Inconclusive("Only applies to Windows");
        }

        // Act: Se consulta el separador de rutas del sistema.
        var separator = Path.DirectorySeparatorChar;

        // Assert: Windows usa la barra invertida.
        Assert.AreEqual('\\', separator);
    }
}
