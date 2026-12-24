using LinearAlgebra;

Console.WriteLine("=== Демонстрация MathVector ===");

double[] array = { 2, 4, 6 };
IMathVector a = new MathVector(array);

List<double> list = new List<double> { 1, 2, 3 };
IMathVector b = new MathVector(list);

IMathVector c = new MathVector((IEnumerable<double>)a);

Console.WriteLine("\n1. Создание векторов:");

Console.Write("Вектор a (из массива): ");
PrintVector(a);

Console.Write("Вектор b (из списка): ");
PrintVector(b);

Console.Write("Вектор c (из вектора a): ");
PrintVector(c);

Console.WriteLine("\n2. Свойства вектора:");

Console.WriteLine($"Размерность a: {a.Dimensions}");
Console.WriteLine($"Длина a: {a.Length:F2}");

Console.WriteLine($"Первая координата a: {a[0]}");

a[0] = 10;

Console.WriteLine($"Первая координата после изменения: {a[0]}");

Console.Write("Изменённый вектор a: ");
PrintVector(a);

Console.Write("Вектор c остался прежним: ");
PrintVector(c);


Console.WriteLine("\n3. Операции с числом:");

IMathVector x = new MathVector(new double[] { 2, 4, 6 });

Console.Write("Исходный вектор: ");
PrintVector(x);

Console.Write("Прибавление числа 3: ");
PrintVector(x.SumNumber(3));

Console.Write("Умножение на число 3: ");
PrintVector(x.MultiplyNumber(3));

Console.Write("Деление на число 2: ");
PrintVector(x.DivideVectorByNumber(2));

Console.Write("Исходный вектор после операций: ");
PrintVector(x);


Console.WriteLine("\n4. Операции между векторами:");

IMathVector y = new MathVector(new double[] { 1, 2, 3 });

Console.Write("Вектор x: ");
PrintVector(x);

Console.Write("Вектор y: ");
PrintVector(y);

Console.Write("Сложение: ");
PrintVector(x.Sum(y));

Console.Write("Покомпонентное умножение: ");
PrintVector(x.Multiply(y));

Console.Write("Покомпонентное деление: ");
PrintVector(x.Divide(y));

Console.WriteLine($"Скалярное произведение: {x.ScalarMultiply(y)}");
Console.WriteLine($"Евклидово расстояние: {x.CalcDistance(y):F4}");



Console.WriteLine("\n5. Перегруженные операторы:");

Console.Write("x + y = ");
PrintVector((MathVector)x + y);

Console.Write("x - y = ");
PrintVector((MathVector)x - y);

Console.Write("x * y = ");
PrintVector((MathVector)x * y);

Console.Write("x / y = ");
PrintVector((MathVector)x / y);

Console.WriteLine($"x % y = {(MathVector)x % y}");

Console.Write("x + 3 = ");
PrintVector((MathVector)x + 3);

Console.Write("x - 3 = ");
PrintVector((MathVector)x - 3);

Console.Write("x * 3 = ");
PrintVector((MathVector)x * 3);

Console.Write("x / 2 = ");
PrintVector((MathVector)x / 2);

Console.Write("3 + x = ");
PrintVector(3 + (MathVector)x);

Console.Write("3 - x = ");
PrintVector(3 - (MathVector)x);

Console.Write("3 * x = ");
PrintVector(3 * (MathVector)x);

Console.Write("12 / x = ");
PrintVector(12 / (MathVector)x);

Console.WriteLine("\n6.Перебор координат через foreach:");

foreach (double coordinate in x)
{
    Console.WriteLine(coordinate);
}

Console.WriteLine("\n7. Проверка обработки ошибок:");

try
{
    x.DivideVectorByNumber(0);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка деления на ноль: {ex.Message}");
}

try
{
    IMathVector shortVector = new MathVector(new double[] { 1, 2 });
    x.Sum(shortVector);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Ошибка размерностей: {ex.Message}");
}

try
{
    IMathVector emptyVector = new MathVector(Array.Empty<double>());
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Ошибка создания вектора: {ex.Message}");
}

try
{
    Console.WriteLine(x[100]);
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine($"Ошибка индекса: {ex.Message}");
}

static void PrintVector(IMathVector vector)
{
    Console.Write("(");

    for (int i = 0; i < vector.Dimensions; i++)
    {
        Console.Write(vector[i]);

        if (i < vector.Dimensions - 1)
        {
            Console.Write(", ");
        }
    }

    Console.WriteLine(")");
}

