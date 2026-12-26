# Unit Testing Demo

Demo project for unit testing in .NET 10 using the three testing frameworks supported by Microsoft: **MSTest**, **NUnit**, and **xUnit**.

## Project Structure

```
UnitTestingDemo.slnx
├── UnitTestingDemo.Library/
│   ├── Accounts/               # Depósitos y retiros
│   ├── Clients/                # Clientes y sus categorías
│   ├── Logging/                # Contrato, implementación y doble de prueba
│   ├── Operations/             # Operaciones matemáticas
│   └── Products/               # Precios y descuentos
│
├── UnitTestingDemo.MsTest/         # Pruebas con MSTest y Moq
├── UnitTestingDemo.NUnit/          # Pruebas con NUnit y Moq
└── UnitTestingDemo.XUnit/          # Pruebas con xUnit y Moq
```

## Concepts Covered

- **Arrange / Act / Assert** (AAA pattern)
- **Parameterized tests**: `[TestCase]` (NUnit), `[InlineData]` (xUnit), `[DataRow]` (MSTest)
- **Mocking with Moq**: Setup, Verify, Callbacks, properties, `out`/`ref` parameters
- **Fake objects**: `FakeLogger` as a manual test double
- **Varied assertions**: equality, ranges, types, collections, exceptions, nullability
- **Call verification**: `Verify`, `VerifySet`, `VerifyGet`, `Times`

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or higher

## Running

```bash
# Restaurar los paquetes y compilar
dotnet build

# Ejecutar todas las pruebas
dotnet test

# Ejecutar las pruebas de un framework concreto
dotnet test UnitTestingDemo.MsTest/UnitTestingDemo.MsTest.csproj
dotnet test UnitTestingDemo.NUnit/UnitTestingDemo.NUnit.csproj
dotnet test UnitTestingDemo.XUnit/UnitTestingDemo.XUnit.csproj
```

## NuGet Packages

| Package | Version | Project |
|---|---|---|
| Microsoft.NET.Test.Sdk | 18.13.0 | All |
| MSTest.TestAdapter | 4.5.3 | MSTest |
| MSTest.TestFramework | 4.5.3 | MSTest |
| NUnit | 5.0.0 | NUnit |
| NUnit3TestAdapter | 6.4.0 | NUnit |
| NUnit.Analyzers | 4.16.0 | NUnit |
| xunit | 2.9.3 | xUnit |
| xunit.runner.visualstudio | 4.0.2 | xUnit |
| Moq | 4.21.0 | All test projects |
| coverlet.collector | 10.1.1 | MSTest, NUnit |
