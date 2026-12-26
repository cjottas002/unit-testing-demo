using UnitTestingDemo.Library.Accounts;
using UnitTestingDemo.Library.Logging;

namespace UnitTestingDemo.MsTest.FrameworkFeatures;

/// <summary>
/// Muestra qué se ejecuta una vez por clase y qué se ejecuta en cada prueba.
/// </summary>
[TestClass]
public class LifecycleMsTest
{
    private static int _classSetups;
    private static int _openSessions;

    private BankAccount _account = null!;

    [ClassInitialize]
    public static void SetUpClass(TestContext context)
    {
        // Una vez, antes de la primera prueba. Debe ser estático. Es el lugar para recursos costosos, como un contenedor.
        _classSetups++;
    }

    [ClassCleanup]
    public static void CleanUpClass()
    {
        // Una vez, después de la última prueba. Aquí se liberan los recursos compartidos.
    }

    [TestInitialize]
    public void SetUp()
    {
        // Antes de cada prueba.
        _openSessions++;
        _account = new BankAccount(new FakeLogger()) { Balance = 100 };
    }

    [TestCleanup]
    public void CleanUp()
    {
        // Después de cada prueba, también si falla.
        _openSessions--;
    }

    [TestMethod]
    [DataRow(100)]
    [DataRow(40)]
    public void EachTestStartsFromACleanState(int amount)
    {
        // Arrange: La cuenta empieza con saldo 100 en cada caso, aunque el anterior lo haya gastado.
        var initialBalance = _account.GetBalance();

        // Act: Se retira el importe del caso.
        _account.Withdraw(amount);

        // Assert: La preparación por clase se ejecuta una sola vez. La de cada prueba crea otra cuenta y la limpieza cierra la sesión anterior.
        Assert.AreEqual(100, initialBalance);
        Assert.AreEqual(1, _classSetups);
        Assert.AreEqual(1, _openSessions);
    }
}
