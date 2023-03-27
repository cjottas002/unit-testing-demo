# Unit Test Demo

Demo project for unit testing in .NET 8 using the three testing frameworks supported by Microsoft: **MSTest**, **NUnit**, and **xUnit**.

## Project Structure

```
UnitTestDemo.sln
├── DemoLibrary/                # Library with business logic
│   ├── Client.cs               # Client management (basic/premium)
│   ├── BankAccount.cs          # Banking operations (deposit/withdraw)
│   ├── GeneralLogger.cs        # Logger interfaces and classes (+ FakeLogger)
│   ├── Operation.cs            # Mathematical operations
│   └── Product.cs              # Price calculation with discounts
│
├── DemoLibrary.MSTest/         # Tests with MSTest
├── DemoLibrary.NUnit/          # Tests with NUnit + Moq
└── DemoLibrary.xUnit/          # Tests with xUnit + Moq
```

## Concepts Covered

- **Arrange / Act / Assert** (AAA pattern)
- **Parameterized tests**: `[TestCase]` (NUnit), `[InlineData]` (xUnit), `[DataRow]` (MSTest)
- **Mocking with Moq**: Setup, Verify, Callbacks, properties, `out`/`ref` parameters
- **Fake objects**: `FakeLogger` as a manual test double
- **Varied assertions**: equality, ranges, types, collections, exceptions, nullability
- **Call verification**: `Verify`, `VerifySet`, `VerifyGet`, `Times`

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher

## Running

```bash
# Restore packages and build
dotnet build

# Run all tests
dotnet test

# Run tests for a specific framework
dotnet test DemoLibrary.MSTest/DemoLibrary.MSTest.csproj
dotnet test DemoLibrary.NUnit/DemoLibrary.NUnit.csproj
dotnet test DemoLibrary.xUnit/DemoLibrary.xUnit.csproj
```

## NuGet Packages

| Package | Version | Project |
|---|---|---|
| Microsoft.NET.Test.Sdk | 18.3.0 | All |
| MSTest.TestAdapter | 4.1.0 | MSTest |
| MSTest.TestFramework | 4.1.0 | MSTest |
| NUnit | 4.5.1 | NUnit |
| NUnit3TestAdapter | 6.2.0 | NUnit |
| NUnit.Analyzers | 4.12.0 | NUnit |
| xunit | 2.9.3 | xUnit |
| xunit.runner.visualstudio | 3.1.5 | xUnit |
| Moq | 4.20.72 | All test projects |
| coverlet.collector | 8.0.1 | MSTest, NUnit |
