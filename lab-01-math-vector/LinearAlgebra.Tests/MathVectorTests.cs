using System;
using System.Collections.Generic;
using LinearAlgebra;
using Xunit;

namespace LinearAlgebra.Tests
{
    public class MathVectorTests
    {
        #region 01. Конструктор и размерность

        [Fact]
        public void Constructor_ValidArray_CreatesVector()
        {
            double[] values = { 2, 4, 6 };

            IMathVector vector = new MathVector(values);

            Assert.Equal(3, vector.Dimensions);
            Assert.Equal(2.0, vector[0]);
            Assert.Equal(4.0, vector[1]);
            Assert.Equal(6.0, vector[2]);
        }

        [Fact]
        public void Constructor_ValidList_CreatesVector()
        {
            List<double> values = new List<double> { 1, 3, 5 };

            IMathVector vector = new MathVector(values);

            Assert.Equal(3, vector.Dimensions);
            Assert.Equal(1.0, vector[0]);
            Assert.Equal(3.0, vector[1]);
            Assert.Equal(5.0, vector[2]);
        }

        [Fact]
        public void Constructor_FromVector_CreatesIndependentCopy()
        {
            IMathVector original = new MathVector(
                new double[] { 2, 4, 6 });

            IMathVector copy = new MathVector(
                (IEnumerable<double>)original);

            original[0] = 100;

            Assert.Equal(2.0, copy[0]);
            Assert.Equal(4.0, copy[1]);
            Assert.Equal(6.0, copy[2]);
        }

        [Fact]
        public void Constructor_OneElement_CreatesVector()
        {
            double[] values = { 7 };

            IMathVector vector = new MathVector(values);

            Assert.Equal(1, vector.Dimensions);
            Assert.Equal(7.0, vector[0]);
        }

        [Fact]
        public void Constructor_OriginalArrayModified_DoesNotChangeVector()
        {
            double[] values = { 2, 4, 6 };
            IMathVector vector = new MathVector(values);

            values[0] = 100;

            Assert.Equal(2.0, vector[0]);
            Assert.Equal(4.0, vector[1]);
            Assert.Equal(6.0, vector[2]);
        }

        [Fact]
        public void Constructor_OriginalListModified_DoesNotChangeVector()
        {
            List<double> values = new List<double> { 2, 4, 6 };
            IMathVector vector = new MathVector(values);

            values[0] = 100;
            values.Add(8);

            Assert.Equal(3, vector.Dimensions);
            Assert.Equal(2.0, vector[0]);
            Assert.Equal(4.0, vector[1]);
            Assert.Equal(6.0, vector[2]);
        }

        [Fact]
        public void Constructor_EmptyArray_ThrowsArgumentException()
        {
            double[] values = Array.Empty<double>();

            Assert.Throws<ArgumentException>(() => new MathVector(values));
        }

        [Fact]
        public void Constructor_EmptyList_ThrowsArgumentException()
        {
            List<double> values = new List<double>();

            Assert.Throws<ArgumentException>(() => new MathVector(values));
        }

        [Fact]
        public void Constructor_Null_ThrowsArgumentNullException()
        {
            IEnumerable<double> values = null!;

            Assert.Throws<ArgumentNullException>(
                () => new MathVector(values));
        }

        #endregion

        #region 02. Индексатор

        [Theory]
        [InlineData(0, 10)]
        [InlineData(2, 30)]
        public void Indexer_ValidBoundaryIndex_ReturnsCoordinate(
            int index, double expected)
        {
            IMathVector vector = new MathVector(
                new double[] { 10, 20, 30 });

            double result = vector[index];

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Indexer_SetValue_UpdatesCoordinate()
        {
            IMathVector vector = new MathVector(
                new double[] { 10, 20, 30 });

            vector[1] = 100;

            Assert.Equal(100.0, vector[1]);
        }

        [Theory]
        [InlineData(0, 111)]
        [InlineData(2, 333)]
        public void Indexer_SetBoundaryIndex_UpdatesCoordinate(int index, double expected)
        {
            IMathVector vector = new MathVector(new double[] { 10, 20, 30 });

            vector[index] = expected;

            Assert.Equal(expected, vector[index]);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        public void Indexer_InvalidIndex_ThrowsIndexOutOfRangeException(int index)
        {
            IMathVector vector = new MathVector(
                new double[] { 10, 20, 30 });

            Assert.Throws<IndexOutOfRangeException>(
                () => { double value = vector[index]; });
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        public void Indexer_SetInvalidIndex_ThrowsIndexOutOfRangeException(int index)
        {
            IMathVector vector = new MathVector(new double[] { 10, 20, 30 });

            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                vector[index] = 100;
            });
        }

        #endregion

        #region 03. Длина вектора

        [Theory]
        [InlineData(0, 0, 0, 0)]
        [InlineData(1, 0, 0, 1)]
        [InlineData(3, 4, 0, 5)]
        [InlineData(-3, -4, 0, 5)]
        public void Length_DifferentVectors_ReturnsCorrectLength(
            double x, double y, double z, double expected)
        {
            IMathVector vector = new MathVector(
                new double[] { x, y, z });

            double result = vector.Length;

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Length_OneNegativeCoordinate_ReturnsAbsoluteValue()
        {
            IMathVector vector = new MathVector(new double[] { -7 });

            Assert.Equal(7.0, vector.Length);
        }

        [Fact]
        public void Length_AfterCoordinateChange_RecalculatesLength()
        {
            IMathVector vector = new MathVector(new double[] { 3, 4 });

            Assert.Equal(5.0, vector.Length);

            vector[0] = 0;

            Assert.Equal(4.0, vector.Length);
        }

        #endregion

        #region 04. Перебор координат IEnumerable

        [Fact]
        public void GetEnumerator_ValidVector_ReturnsAllCoordinates()
        {
            IMathVector vector = new MathVector(new double[] { 2, 4, 6 });

            List<double> result = new List<double>();

            foreach (double coordinate in vector)
            {
                result.Add(coordinate);
            }

            Assert.Equal(new double[] { 2, 4, 6 }, result);
        }

        [Fact]
        public void GetEnumerator_CoordinateChanged_ReturnsUpdatedValues()
        {
            IMathVector vector = new MathVector(new double[] { 2, 4, 6 });
            vector[1] = 10;
            List<double> result = new List<double>();

            foreach (double value in vector)
            {
                result.Add(value);
            }

            Assert.Equal(new double[] { 2, 10, 6 }, result);
        }

        #endregion

        #region 05. Математические операции с числом

        [Theory]
        [InlineData(3, 5, 7, 9)]
        [InlineData(-3, -1, 1, 3)]
        [InlineData(0, 2, 4, 6)]
        public void SumNumber_DifferentNumbers_ReturnsCorrectVector(
            double number,
            double expected0,
            double expected1,
            double expected2)
        {
            IMathVector vector = new MathVector(new double[] { 2, 4, 6 });

            IMathVector result = vector.SumNumber(number);

            Assert.Equal(expected0, result[0]);
            Assert.Equal(expected1, result[1]);
            Assert.Equal(expected2, result[2]);
        }

        [Theory]
        [InlineData(2, 4, 8, 12)]
        [InlineData(-2, -4, -8, -12)]
        [InlineData(0, 0, 0, 0)]
        public void MultiplyNumber_DifferentNumbers_ReturnsCorrectVector(
            double number,
            double expected0,
            double expected1,
            double expected2)
        {
            IMathVector vector = new MathVector(new double[] { 2, 4, 6 });

            IMathVector result = vector.MultiplyNumber(number);

            Assert.Equal(expected0, result[0]);
            Assert.Equal(expected1, result[1]);
            Assert.Equal(expected2, result[2]);
        }

        [Theory]
        [InlineData(2, 1, 2, 3)]
        [InlineData(-2, -1, -2, -3)]
        public void DivideVectorByNumber_NonZeroNumber_ReturnsCorrectVector(
            double number,
            double expected0,
            double expected1,
            double expected2)
        {
            IMathVector vector = new MathVector(new double[] { 2, 4, 6 });

            IMathVector result = vector.DivideVectorByNumber(number);

            Assert.Equal(expected0, result[0]);
            Assert.Equal(expected1, result[1]);
            Assert.Equal(expected2, result[2]);
        }

        [Fact]
        public void DivideVectorByNumber_Zero_ThrowsDivideByZeroException()
        {
            IMathVector vector = new MathVector(new double[] { 2, 4, 6 });

            Assert.Throws<DivideByZeroException>(
                () => vector.DivideVectorByNumber(0));
        }

        #endregion

        #region 06. Математические операции с векторами

        [Fact]
        public void Sum_SameDimensions_ReturnsCorrectVector()
        {
            IMathVector a = new MathVector(new double[] { 2, 4, 6 });
            IMathVector b = new MathVector(new double[] { 1, 2, 3 });

            IMathVector result = a.Sum(b);

            Assert.Equal(3.0, result[0]);
            Assert.Equal(6.0, result[1]);
            Assert.Equal(9.0, result[2]);
        }

        [Fact]
        public void Sum_NegativeAndZeroCoordinates_ReturnsCorrectVector()
        {
            IMathVector a = new MathVector(new double[] { -2, 0, 5 });
            IMathVector b = new MathVector(new double[] { 3, -4, -5 });

            IMathVector result = a.Sum(b);

            Assert.Equal(1.0, result[0]);
            Assert.Equal(-4.0, result[1]);
            Assert.Equal(0.0, result[2]);
        }

        [Fact]
        public void Multiply_SameDimensions_ReturnsCorrectVector()
        {
            IMathVector a = new MathVector(new double[] { 2, 4, 6 });
            IMathVector b = new MathVector(new double[] { 1, 2, 3 });

            IMathVector result = a.Multiply(b);

            Assert.Equal(2.0, result[0]);
            Assert.Equal(8.0, result[1]);
            Assert.Equal(18.0, result[2]);
        }

        [Fact]
        public void Multiply_NegativeAndZeroCoordinates_ReturnsCorrectVector()
        {
            IMathVector a = new MathVector(new double[] { -2, 0, 5 });
            IMathVector b = new MathVector(new double[] { 3, -4, -5 });

            IMathVector result = a.Multiply(b);

            Assert.Equal(-6.0, result[0]);
            Assert.Equal(0.0, result[1]);
            Assert.Equal(-25.0, result[2]);
        }

        [Fact]
        public void Divide_NonZeroCoordinates_ReturnsCorrectVector()
        {
            IMathVector a = new MathVector(new double[] { 2, 4, 6 });
            IMathVector b = new MathVector(new double[] { 1, 2, 3 });

            IMathVector result = a.Divide(b);

            Assert.Equal(2.0, result[0]);
            Assert.Equal(2.0, result[1]);
            Assert.Equal(2.0, result[2]);
        }

        [Fact]
        public void Divide_ZeroNumeratorAndNegativeCoordinates_ReturnsCorrectVector()
        {
            IMathVector a = new MathVector(new double[] { 0, -12, 6 });
            IMathVector b = new MathVector(new double[] { -2, 3, -2 });

            IMathVector result = a.Divide(b);

            Assert.Equal(0.0, result[0]);
            Assert.Equal(-4.0, result[1]);
            Assert.Equal(-3.0, result[2]);
        }

        [Theory]
        [InlineData(1, 2, 3, 4, 5, 6, 32)]
        [InlineData(1, 0, 0, 0, 1, 0, 0)]
        [InlineData(-1, 2, -3, 4, -5, 6, -32)]
        public void ScalarMultiply_DifferentVectors_ReturnsCorrectResult(
            double a1, double a2, double a3,
            double b1, double b2, double b3,
            double expected)
        {
            IMathVector a = new MathVector(new double[] { a1, a2, a3 });
            IMathVector b = new MathVector(new double[] { b1, b2, b3 });

            double result = a.ScalarMultiply(b);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void ScalarMultiply_OneDimensionalVectors_ReturnsProduct()
        {
            IMathVector a = new MathVector(new double[] { 4 });
            IMathVector b = new MathVector(new double[] { -3 });

            Assert.Equal(-12.0, a.ScalarMultiply(b));
        }

        [Theory]
        [InlineData(1, 2, 4, 6, 5)]
        [InlineData(3, 4, 3, 4, 0)]
        [InlineData(-1, -2, 2, 2, 5)]
        public void CalcDistance_DifferentVectors_ReturnsCorrectDistance(
            double x1, double y1,
            double x2, double y2,
            double expected)
        {
            IMathVector a = new MathVector(new double[] { x1, y1 });
            IMathVector b = new MathVector(new double[] { x2, y2 });

            double result = a.CalcDistance(b);

            Assert.Equal(expected, result, 10);
        }

        [Fact]
        public void CalcDistance_OneDimensionalVectors_ReturnsAbsoluteDifference()
        {
            IMathVector a = new MathVector(new double[] { -2 });
            IMathVector b = new MathVector(new double[] { 3 });

            Assert.Equal(5.0, a.CalcDistance(b));
        }

        #endregion

        #region 07. Ошибки математических методов

        [Theory]
        [InlineData("Sum")]
        [InlineData("Multiply")]
        [InlineData("Divide")]
        [InlineData("ScalarMultiply")]
        [InlineData("CalcDistance")]
        public void VectorOperation_DifferentDimensions_ThrowsArgumentException(
            string operation)
        {
            IMathVector a = new MathVector(new double[] { 1, 2, 3 });
            IMathVector b = new MathVector(new double[] { 4, 5 });

            Assert.Throws<ArgumentException>(() =>
            {
                switch (operation)
                {
                    case "Sum":
                        a.Sum(b);
                        break;
                    case "Multiply":
                        a.Multiply(b);
                        break;
                    case "Divide":
                        a.Divide(b);
                        break;
                    case "ScalarMultiply":
                        a.ScalarMultiply(b);
                        break;
                    case "CalcDistance":
                        a.CalcDistance(b);
                        break;
                }
            });
        }

        [Theory]
        [InlineData("Sum")]
        [InlineData("Multiply")]
        [InlineData("Divide")]
        [InlineData("ScalarMultiply")]
        [InlineData("CalcDistance")]

        public void VectorOperation_Null_ThrowsArgumentNullException(string operation)
        {
            IMathVector vector = new MathVector(new double[] { 1, 2, 3 });

            IMathVector nullVector = null!;

            Assert.Throws<ArgumentNullException>(() =>
            {
                switch (operation)
                {
                    case "Sum":
                        vector.Sum(nullVector);
                        break;
                    case "Multiply":
                        vector.Multiply(nullVector);
                        break;
                    case "Divide":
                        vector.Divide(nullVector);
                        break;
                    case "ScalarMultiply":
                        vector.ScalarMultiply(nullVector);
                        break;
                    case "CalcDistance":
                        vector.CalcDistance(nullVector);
                        break;
                }
            });
        }

        [Theory]
        [InlineData(0, 2, 3)]
        [InlineData(1, 0, 3)]
        [InlineData(1, 2, 0)]
        public void Divide_ZeroCoordinate_ThrowsDivideByZeroException(
            double x, double y, double z)
        {
            IMathVector a = new MathVector(new double[] { 2, 4, 6 });
            IMathVector b = new MathVector(new double[] { x, y, z });

            Assert.Throws<DivideByZeroException>(() => a.Divide(b));
        }

        #endregion

        #region 08. Независимость результата и исходных векторов

        [Theory]
        [InlineData("SumNumber")]
        [InlineData("MultiplyNumber")]
        [InlineData("DivideVectorByNumber")]
        public void NumberOperation_DoesNotModifyOriginalVector(string operation)
        {
            IMathVector vector = new MathVector(new double[] { 2, 4, 6 });

            IMathVector result = operation switch
            {
                "SumNumber" => vector.SumNumber(2),
                "MultiplyNumber" => vector.MultiplyNumber(2),
                "DivideVectorByNumber" => vector.DivideVectorByNumber(2),
                _ => throw new ArgumentException("Неизвестная операция")
            };

            Assert.Equal(new double[] { 2, 4, 6 }, new double[]
            {
                vector[0], vector[1], vector[2]
            });

            Assert.NotSame(vector, result);
        }

        [Theory]
        [InlineData("Sum")]
        [InlineData("Multiply")]
        [InlineData("Divide")]
        public void VectorOperation_DoesNotModifyOriginalVectors(string operation)
        {
            IMathVector a = new MathVector(new double[] { 2, 4, 6 });
            IMathVector b = new MathVector(new double[] { 1, 2, 3 });

            IMathVector result = operation switch
            {
                "Sum" => a.Sum(b),
                "Multiply" => a.Multiply(b),
                "Divide" => a.Divide(b),
                _ => throw new ArgumentException("Неизвестная операция")
            };

            Assert.Equal(new double[] { 2, 4, 6 }, new double[]
            {
                a[0], a[1], a[2]
            });

            Assert.Equal(new double[] { 1, 2, 3 }, new double[]
            {
                b[0], b[1], b[2]
            });

            Assert.NotSame(a, result);
            Assert.NotSame(b, result);
        }

        [Fact]
        public void SumNumber_ResultModified_DoesNotModifySource()
        {
            IMathVector source = new MathVector(new double[] { 2, 4, 6 });
            IMathVector result = source.SumNumber(3);

            result[0] = 100;

            Assert.Equal(2.0, source[0]);
            Assert.NotSame(source, result);
        }

        [Fact]
        public void Sum_ResultModified_DoesNotModifyOperands()
        {
            IMathVector a = new MathVector(new double[] { 2, 4, 6 });
            IMathVector b = new MathVector(new double[] { 1, 2, 3 });
            IMathVector result = a.Sum(b);

            result[0] = 100;

            Assert.Equal(2.0, a[0]);
            Assert.Equal(1.0, b[0]);
            Assert.NotSame(a, result);
            Assert.NotSame(b, result);
        }

        #endregion

        #region 09. Перегруженные операторы на корректных данных

        [Theory]
        [InlineData("+", 3, 6, 9)]
        [InlineData("-", 1, 2, 3)]
        [InlineData("*", 2, 8, 18)]
        [InlineData("/", 2, 2, 2)]
        public void VectorOperator_ValidVectors_ReturnsCorrectVector(
            string operation,
            double expected0,
            double expected1,
            double expected2)
        {
            MathVector a = new MathVector(new double[] { 2, 4, 6 });
            MathVector b = new MathVector(new double[] { 1, 2, 3 });

            IMathVector result = operation switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => a / b,
                _ => throw new ArgumentException("Неизвестная операция")
            };

            Assert.Equal(expected0, result[0]);
            Assert.Equal(expected1, result[1]);
            Assert.Equal(expected2, result[2]);
        }

        [Fact]
        public void ModuloOperator_ValidVectors_ReturnsScalarProduct()
        {
            MathVector a = new MathVector(new double[] { 2, 4, 6 });
            MathVector b = new MathVector(new double[] { 1, 2, 3 });

            double result = a % b;

            Assert.Equal(28.0, result);
        }

        [Theory]
        [InlineData("+", 3, 5, 7, 9)]
        [InlineData("-", 3, -1, 1, 3)]
        [InlineData("*", 3, 6, 12, 18)]
        [InlineData("/", 2, 1, 2, 3)]
        public void VectorNumberOperator_ValidNumber_ReturnsCorrectVector(
            string operation,
            double number,
            double expected0,
            double expected1,
            double expected2)
        {
            MathVector vector = new MathVector(new double[] { 2, 4, 6 });

            IMathVector result = operation switch
            {
                "+" => vector + number,
                "-" => vector - number,
                "*" => vector * number,
                "/" => vector / number,
                _ => throw new ArgumentException("Неизвестная операция")
            };

            Assert.Equal(expected0, result[0]);
            Assert.Equal(expected1, result[1]);
            Assert.Equal(expected2, result[2]);
        }

        [Theory]
        [InlineData("+", 3, 5, 7, 9)]
        [InlineData("-", 3, 1, -1, -3)]
        [InlineData("*", 3, 6, 12, 18)]
        [InlineData("/", 12, 6, 3, 2)]
        public void NumberVectorOperator_ValidNumber_ReturnsCorrectVector(
            string operation,
            double number,
            double expected0,
            double expected1,
            double expected2)
        {
            MathVector vector = new MathVector(new double[] { 2, 4, 6 });

            IMathVector result = operation switch
            {
                "+" => number + vector,
                "-" => number - vector,
                "*" => number * vector,
                "/" => number / vector,
                _ => throw new ArgumentException("Неизвестная операция")
            };

            Assert.Equal(expected0, result[0]);
            Assert.Equal(expected1, result[1]);
            Assert.Equal(expected2, result[2]);
        }

        [Fact]
        public void NumberVectorDivision_NegativeCoordinates_ReturnsCorrectVector()
        {
            MathVector vector = new MathVector(new double[] { -2, 4, -6 });

            IMathVector result = 12 / vector;

            Assert.Equal(-6.0, result[0]);
            Assert.Equal(3.0, result[1]);
            Assert.Equal(-2.0, result[2]);
        }

        [Fact]
        public void NumberVectorDivision_ZeroNumerator_ReturnsZeroVector()
        {
            MathVector vector = new MathVector(new double[] { 2, 4, 6 });

            IMathVector result = 0 / vector;

            Assert.Equal(0.0, result[0]);
            Assert.Equal(0.0, result[1]);
            Assert.Equal(0.0, result[2]);
        }

        [Theory]
        [InlineData("+")]
        [InlineData("-")]
        [InlineData("*")]
        [InlineData("/")]
        [InlineData("%")]
        public void VectorOperator_ValidVectors_DoesNotModifyOperands(string operation)
        {
            MathVector a = new MathVector(new double[] { 2, 4, 6 });
            MathVector b = new MathVector(new double[] { 1, 2, 3 });

            switch (operation)
            {
                case "+":
                    _ = a + b;
                    break;
                case "-":
                    _ = a - b;
                    break;
                case "*":
                    _ = a * b;
                    break;
                case "/":
                    _ = a / b;
                    break;
                case "%":
                    _ = a % b;
                    break;
            }

            Assert.Equal(new double[] { 2, 4, 6 }, new double[] { a[0], a[1], a[2] });
            Assert.Equal(new double[] { 1, 2, 3 }, new double[] { b[0], b[1], b[2] });
        }

        #endregion

        #region 10. Перегруженные операторы: ошибки

        [Theory]
        [InlineData("VectorDivideVectorByNumber")]
        [InlineData("NumberDivideVector")]
        [InlineData("VectorDivideVector")]
        public void DivisionOperator_ZeroDivisor_ThrowsDivideByZeroException(
            string operation)
        {
            MathVector a = new MathVector(new double[] { 2, 4, 6 });
            MathVector b = new MathVector(new double[] { 1, 0, 3 });

            Assert.Throws<DivideByZeroException>(() =>
            {
                switch (operation)
                {
                    case "VectorDivideVectorByNumber":
                        MathVector result1 = a / 0;
                        break;
                    case "NumberDivideVector":
                        MathVector result2 = 12 / b;
                        break;
                    case "VectorDivideVector":
                        MathVector result3 = a / b;
                        break;
                }
            });
        }

        [Theory]
        [InlineData("+")]
        [InlineData("-")]
        [InlineData("*")]
        [InlineData("/")]
        [InlineData("%")]
        public void VectorOperator_DifferentDimensions_ThrowsArgumentException(string operation)
        {
            MathVector a = new MathVector(new double[] { 1, 2, 3 });
            MathVector b = new MathVector(new double[] { 4, 5 });

            Assert.Throws<ArgumentException>(() =>
            {
                switch (operation)
                {
                    case "+":
                        _ = a + b;
                        break;
                    case "-":
                        _ = a - b;
                        break;
                    case "*":
                        _ = a * b;
                        break;
                    case "/":
                        _ = a / b;
                        break;
                    case "%":
                        _ = a % b;
                        break;
                }
            });
        }

        [Theory]
        [InlineData("+")]
        [InlineData("-")]
        [InlineData("*")]
        [InlineData("/")]
        [InlineData("%")]
        public void VectorOperator_NullRight_ThrowsArgumentNullException(string operation)
        {
            MathVector a = new MathVector(new double[] { 1, 2, 3 });
            IMathVector b = null!;

            Assert.Throws<ArgumentNullException>(() =>
            {
                switch (operation)
                {
                    case "+":
                        _ = a + b;
                        break;
                    case "-":
                        _ = a - b;
                        break;
                    case "*":
                        _ = a * b;
                        break;
                    case "/":
                        _ = a / b;
                        break;
                    case "%":
                        _ = a % b;
                        break;
                }
            });
        }

        #endregion

    }
}
