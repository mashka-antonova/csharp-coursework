using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

namespace LinearAlgebra
{
    public class MathVector : IMathVector, IEnumerable<double>
    {
        private readonly double[] coordinates;

        public MathVector(IEnumerable<double> values)
        {
            if (values == null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            coordinates = values.ToArray();

            if (coordinates.Length == 0)
            {
                throw new ArgumentException("Вектор не может быть пустым.");
            }
        }

        public int Dimensions
        {
            get { return coordinates.Length; }
        }

        public double this[int i]
        {
            get { return coordinates[i]; }
            set { coordinates[i] = value; }
        }

        public double Length
        {
            get
            {
                double sum = 0;

                for (int i = 0; i < coordinates.Length; i++)
                {
                    sum += coordinates[i] * coordinates[i];
                }

                return Math.Sqrt(sum);
            }
        }

        public IEnumerator<double> GetEnumerator()
        {
            return ((IEnumerable<double>)coordinates).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public IMathVector SumNumber(double number)
        {
            double[] result = new double[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                result[i] = coordinates[i] + number;
            }

            return new MathVector(result);
        }

        public IMathVector MultiplyNumber(double number)
        {
            double[] result = new double[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                result[i] = coordinates[i] * number;
            }

            return new MathVector(result);
        }

        public IMathVector DivideVectorByNumber(double number)
        {
            if (number == 0)
            {
                throw new DivideByZeroException("Нельзя делить вектор на ноль.");
            }

            double[] result = new double[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                result[i] = coordinates[i] / number;
            }

            return new MathVector(result);
        }

        public IMathVector DivideNumByVector(double number)
        {
            double[] result = new double[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                if (coordinates[i] == 0)
                {
                    throw new DivideByZeroException(
                        "Нельзя делить на нулевую координату вектора.");
                }

                result[i] = number / coordinates[i];
            }

            return new MathVector(result);
        }

        private void ValidateVector(IMathVector vector)
        {
            if (vector == null)
            {
                throw new ArgumentNullException(nameof(vector));
            }

            if (Dimensions != vector.Dimensions)
            {
                throw new ArgumentException(
                    "Размерности векторов должны совпадать.");
            }
        }

        public IMathVector Sum(IMathVector vector)
        {
            ValidateVector(vector);

            double[] result = new double[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                result[i] = coordinates[i] + vector[i];
            }

            return new MathVector(result);
        }

        public IMathVector Multiply(IMathVector vector)
        {
            ValidateVector(vector);

            double[] result = new double[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                result[i] = coordinates[i] * vector[i];
            }

            return new MathVector(result);
        }

        public IMathVector Divide(IMathVector vector)
        {
            ValidateVector(vector);

            double[] result = new double[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                if (vector[i] == 0)
                {
                    throw new DivideByZeroException(
                        "Нельзя делить на вектор, содержащий нулевые координаты.");
                }

                result[i] = coordinates[i] / vector[i];
            }

            return new MathVector(result);
        }

        public double ScalarMultiply(IMathVector vector)
        {
            ValidateVector(vector);

            double result = 0;

            for (int i = 0; i < Dimensions; i++)
            {
                result += coordinates[i] * vector[i];
            }

            return result;
        }

        public double CalcDistance(IMathVector vector)
        {
            ValidateVector(vector);

            double sum = 0;

            for (int i = 0; i < Dimensions; i++)
            {
                double difference = coordinates[i] - vector[i];

                sum += difference * difference;
            }

            return Math.Sqrt(sum);
        }

        public static MathVector operator +(MathVector a, IMathVector b)
        {
            return (MathVector)a.Sum(b);
        }

        public static MathVector operator +(MathVector a, double number)
        {
            return (MathVector)a.SumNumber(number);
        }

        public static MathVector operator -(MathVector a, IMathVector b)
        {
            if (b is null)
                throw new ArgumentNullException(nameof(b));

            IMathVector negativeB = b.MultiplyNumber(-1);

            return (MathVector)a.Sum(negativeB);
        }

        public static MathVector operator -(MathVector a, double number)
        {
            return (MathVector)a.SumNumber(-number);
        }

        public static MathVector operator *(MathVector a, IMathVector b)
        {
            return (MathVector)a.Multiply(b);
        }

        public static MathVector operator *(MathVector a, double number)
        {
            return (MathVector)a.MultiplyNumber(number);
        }

        public static MathVector operator /(MathVector a, IMathVector b)
        {
            return (MathVector)a.Divide(b);
        }

        public static MathVector operator /(MathVector a, double number)
        {
            return (MathVector)a.DivideVectorByNumber(number);
        }

        public static double operator %(MathVector a, IMathVector b)
        {
            return a.ScalarMultiply(b);
        }


        public static MathVector operator +(double number, MathVector a)
        {
            return (MathVector)a.SumNumber(number);
        }

        public static MathVector operator *(double number, MathVector a)
        {
            return (MathVector)a.MultiplyNumber(number);
        }

        public static MathVector operator -(double number, MathVector a)
        {
            IMathVector negativeA = a.MultiplyNumber(-1);

            return (MathVector)negativeA.SumNumber(number);
        }

        public static MathVector operator /(double number, MathVector a)
        {

            return (MathVector)a.DivideNumByVector(number);
        }

    }
}

