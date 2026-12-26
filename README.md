# Unit Testing Demo

Proyecto de demostración de pruebas unitarias en .NET 10 con los tres frameworks más habituales: **MSTest**, **NUnit** y **xUnit**. Los tres cubren los mismos escenarios para poder comparar su sintaxis.

## Estructura del proyecto

```
UnitTestingDemo.slnx
├── UnitTestingDemo.Library/        # Código que se prueba
│   ├── Accounts/                   # Depósitos y retiros
│   ├── Clients/                    # Clientes y sus categorías
│   ├── Logging/                    # Contrato, implementación y doble de prueba (FakeLogger)
│   ├── Operations/                 # Operaciones matemáticas
│   └── Products/                   # Precios, descuentos y consulta asíncrona de productos
│
├── UnitTestingDemo.MsTest/         # Pruebas con MSTest y Moq
├── UnitTestingDemo.NUnit/          # Pruebas con NUnit y Moq
└── UnitTestingDemo.XUnit/          # Pruebas con xUnit v3 y Moq
```

Cada proyecto de pruebas repite las carpetas de la librería. Aparte están los ejemplos que muestran una herramienta en lugar de probar la librería: los de Moq, en `Logging/GeneralLoggerMoq*`, y los de cada framework, en `FrameworkFeatures/`.

## Reglas de la librería

- `Deposit` y `Withdraw` lanzan `ArgumentOutOfRangeException` si el importe es cero o negativo.
- `Withdraw` devuelve `false` y conserva el saldo si no hay fondos suficientes. El resultado no depende del registrador.
- Un cliente es de categoría prémium (`PremiumClient`) a partir de un total de compra de 500.
- `GetPrice` aplica un 20 % de descuento a los clientes con `IsPremium`.
- `GetPriceAsync` lanza `KeyNotFoundException` si el producto no existe.

## Conceptos cubiertos

- **Arrange / Act / Assert** (patrón AAA)
- **Pruebas parametrizadas**: `[DataRow]` (MSTest), `[TestCase]` (NUnit) e `[InlineData]` (xUnit)
- **Mocks con Moq**: `Setup`, callbacks, propiedades y parámetros `out` y `ref`
- **Verificación de llamadas**: `Verify`, `VerifySet`, `VerifyGet`, `VerifyNoOtherCalls` y `Times`
- **Dobles manuales**: `FakeLogger`
- **Aserciones variadas**: igualdad, tolerancia, rangos, tipos, colecciones, excepciones y nulos
- **Valores límite**: umbrales, saldo exacto e importes no válidos
- **Pruebas asíncronas**: resultado, excepción y cancelación (`Products/ProductService*`)

## Equivalencias entre frameworks

Los ejemplos están en `FrameworkFeatures/`, con el mismo nombre en los tres proyectos.

| Concepto | MSTest | NUnit | xUnit |
|---|---|---|---|
| Prueba | `[TestMethod]` | `[Test]` | `[Fact]` |
| Preparar y limpiar cada prueba | `[TestInitialize]` y `[TestCleanup]` | `[SetUp]` y `[TearDown]` | Constructor y `Dispose` |
| Preparar y limpiar la clase | `[ClassInitialize]` y `[ClassCleanup]` | `[OneTimeSetUp]` y `[OneTimeTearDown]` | `IClassFixture<T>` |
| Instancia de la clase | Una por prueba | Una para todas, por defecto | Una por prueba |
| Datos en el atributo | `[DataRow]` | `[TestCase]` | `[Theory]` e `[InlineData]` |
| Datos desde un miembro | `[DynamicData]` | `[TestCaseSource]` | `[MemberData]` |
| Categorías | `[TestCategory]` | `[Category]` | `[Trait]` |
| Saltar siempre | `[Ignore]` | `[Ignore]` | `[Fact(Skip = "…")]` |
| Saltar según una condición | `Assert.Inconclusive` | `Assert.Ignore` | `Assert.SkipUnless` |
| Excepción de un tipo exacto | `ThrowsExactly` | `Throws` | `Throws` |
| Excepción de un tipo o derivado | `Throws` | `Catch` | `ThrowsAny` |

## Requisitos

- [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) o superior

## Ejecución

```bash
# Restaurar los paquetes y compilar
dotnet build

# Ejecutar todas las pruebas
dotnet test

# Ejecutar las pruebas de un framework concreto
dotnet test UnitTestingDemo.MsTest/UnitTestingDemo.MsTest.csproj
dotnet test UnitTestingDemo.NUnit/UnitTestingDemo.NUnit.csproj
dotnet test UnitTestingDemo.XUnit/UnitTestingDemo.XUnit.csproj

# Ejecutar solo una categoría (en xUnit, Category en lugar de TestCategory)
dotnet test UnitTestingDemo.NUnit --filter "TestCategory=Fast"

# Ejecutar todas las pruebas y generar los informes de cobertura
dotnet test --collect "XPlat Code Coverage"
```

El resumen muestra pruebas saltadas a propósito: una pendiente en cada framework y, fuera de Windows, otra que solo se aplica a ese sistema.

## Paquetes NuGet

| Paquete | Versión | Proyecto |
|---|---|---|
| Microsoft.NET.Test.Sdk | 18.13.0 | Todos los de pruebas |
| Moq | 4.21.0 | Todos los de pruebas |
| coverlet.collector | 10.1.1 | Todos los de pruebas |
| MSTest.TestAdapter | 4.5.3 | MSTest |
| MSTest.TestFramework | 4.5.3 | MSTest |
| NUnit | 5.0.0 | NUnit |
| NUnit3TestAdapter | 6.4.0 | NUnit |
| NUnit.Analyzers | 4.16.0 | NUnit |
| xunit.v3.mtp-off | 4.0.4 | xUnit |
| xunit.runner.visualstudio | 4.0.2 | xUnit |

`xunit.v3.mtp-off` es xUnit v3 sin Microsoft.Testing.Platform. Se usa esta variante para que `dotnet test` ejecute los tres proyectos con VSTest; el paquete `xunit.v3` normal exige cambiar de plataforma toda la solución.
