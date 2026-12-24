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

The original solution and project manifests are pending; the C# sources and tests are included. Once those files are restored, use the .NET SDK to build the solution and run `dotnet test`.

Оригинальные файлы решения и проектов будут добавлены позже. Сейчас доступны исходники и тесты. После восстановления файлов сборки выполните сборку и `dotnet test`.
