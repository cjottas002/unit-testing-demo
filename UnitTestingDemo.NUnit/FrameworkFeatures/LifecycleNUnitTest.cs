using UnitTestingDemo.Library.Accounts;
using UnitTestingDemo.Library.Logging;

namespace UnitTestingDemo.NUnit.FrameworkFeatures;

/// <summary>
/// Muestra qué se ejecuta una vez por clase y qué se ejecuta en cada prueba.
/// NUnit reutiliza la misma instancia de la clase, así que SetUp debe recrear el estado de cada prueba.
/// </summary>
[TestFixture]
public class LifecycleNUnitTest
{
    private static int _classSetups;
    private static int _openSessions;

    private BankAccount _account = null!;

    [OneTimeSetUp]
    public void SetUpClass()
    {
        // Una vez, antes de la primera prueba. Es el lugar para recursos costosos, como un contenedor.
        _classSetups++;
    }

    [OneTimeTearDown]
    public void CleanUpClass()
    {
        // Una vez, después de la última prueba. Aquí se liberan los recursos compartidos.
    }

    [SetUp]
    public void SetUp()
    {
        // Antes de cada prueba.
        _openSessions++;
        _account = new BankAccount(new FakeLogger()) { Balance = 100 };
    }

    [TearDown]
    public void CleanUp()
    {
        // Después de cada prueba, también si falla.
        _openSessions--;
    }

    [TestCase(100)]
    [TestCase(40)]
    public void EachTestStartsFromACleanState(int amount)
    {
        // Arrange: La cuenta empieza con saldo 100 en cada caso, aunque el anterior lo haya gastado.
        var initialBalance = _account.GetBalance();

        // Act: Se retira el importe del caso.
        _account.Withdraw(amount);

        // Assert: La preparación por clase se ejecuta una sola vez. La de cada prueba crea otra cuenta y la limpieza cierra la sesión anterior.
        using var assertions = Assert.EnterMultipleScope();
        Assert.That(initialBalance, Is.EqualTo(100));
        Assert.That(_classSetups, Is.EqualTo(1));
        Assert.That(_openSessions, Is.EqualTo(1));
    }
}
