using UnitTestingDemo.Library.Accounts;
using UnitTestingDemo.Library.Logging;

namespace UnitTestingDemo.XUnit.FrameworkFeatures;

/// <summary>
/// Muestra qué se ejecuta una vez por clase y qué se ejecuta en cada prueba.
/// xUnit no tiene atributos para esto: usa el constructor, Dispose y una fixture compartida por la clase.
/// </summary>
public sealed class LifecycleXUnitTest : IClassFixture<LifecycleFixture>, IDisposable
{
    private static int _openSessions;

    private readonly LifecycleFixture _fixture;
    private readonly BankAccount _account;

    public LifecycleXUnitTest(LifecycleFixture fixture)
    {
        // Antes de cada prueba: xUnit crea una instancia nueva de la clase para cada una.
        _openSessions++;
        _fixture = fixture;
        _account = new BankAccount(new FakeLogger()) { Balance = 100 };
    }

    public void Dispose()
    {
        // Después de cada prueba, también si falla.
        _openSessions--;
    }

    [Theory]
    [InlineData(100)]
    [InlineData(40)]
    public void EachTestStartsFromACleanState(int amount)
    {
        // Arrange: La cuenta empieza con saldo 100 en cada caso, aunque el anterior lo haya gastado.
        var initialBalance = _account.GetBalance();

        // Act: Se retira el importe del caso.
        _account.Withdraw(amount);

        // Assert: La preparación por clase se ejecuta una sola vez. La de cada prueba crea otra cuenta y la limpieza cierra la sesión anterior.
        Assert.Equal(100, initialBalance);
        Assert.Equal(1, _fixture.ClassSetups);
        Assert.Equal(1, _openSessions);
    }
}
