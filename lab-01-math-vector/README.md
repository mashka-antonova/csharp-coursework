# MathVector

**Библиотека математических векторов и модульные тесты**

An object-oriented vector library with an interface, arithmetic operations, operator overloading and enumeration. Includes a console demonstration and xUnit tests.

Объектно-ориентированная библиотека векторов с интерфейсом, арифметикой, перегрузкой операторов и перебором координат. Содержит консольную демонстрацию и xUnit-тесты.

## Features / Возможности

- Construction from collections, indexing, dimension and vector length / Создание из коллекций, индексатор, размерность и длина.
- Vector and scalar arithmetic, dot product and Euclidean distance / Операции с векторами и числами, скалярное произведение и евклидово расстояние.
- Operator overloading and validation of incompatible operations / Перегрузка операторов и проверка некорректных операций.
- 50 test methods (Fact and Theory), including parameterized test cases / 50 тестовых методов (Fact и Theory), в том числе параметризованные.

## Structure / Структура

- `LinearAlgebra/` — interface and library / интерфейс и реализация.
- `LinearAlgebra.Tests/` — xUnit test suite / набор модульных тестов.
- `VectorDemo/` — console demonstration / консольная демонстрация.

## Build and test / Сборка и тестирование

Requires .NET 10 SDK. Run the following commands from the repository root. / Требуется .NET 10 SDK. Команды выполняются из корневой папки репозитория.

```bash
dotnet run --project lab-01-math-vector/VectorDemo/VectorDemo.csproj
dotnet test lab-01-math-vector/LinearAlgebra.Tests/LinearAlgebra.Tests.csproj
```

The test suite uses xUnit; dependencies are specified in the original project files. Compilation and test execution have not been verified in this repository.

Тесты используют xUnit, зависимости указаны в оригинальных файлах проектов. Сборка и запуск тестов из этого репозитория пока не проверялись.
