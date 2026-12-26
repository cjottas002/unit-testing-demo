namespace UnitTestingDemo.XUnit.FrameworkFeatures;

/// <summary>
/// xUnit crea una sola instancia para todas las pruebas de la clase. Es el lugar para recursos costosos, como un contenedor.
/// </summary>
public sealed class LifecycleFixture : IDisposable
{
    private static int _classSetups;

    public LifecycleFixture()
    {
        // Una vez, antes de la primera prueba.
        _classSetups++;
    }

    public int ClassSetups => _classSetups;

    public void Dispose()
    {
        // Una vez, después de la última prueba. Aquí se liberan los recursos compartidos.
    }
}
