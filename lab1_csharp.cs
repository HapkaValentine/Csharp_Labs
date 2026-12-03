using System;
using System.Globalization;
using System.Text;

namespace Lab1;
public class LabWork
{
    private const int MinNumber = -1000000;
    private const int MaxNumber = 1000000;
    private const int MaxListLimit = 10000;
    private const int MaxFigureSize = 30;
    private const int MaxArrayLength = 100;
    private const int MinElement = -1000;
    private const int MaxElement = 1000;

    private static readonly CultureInfo RuCulture = new("ru-RU");
    public double Fraction(double x)
    {
        long wholePart = (long)x;

        return x - wholePart;
    }
    public int CharToNum(char x)
    {
        return x - '0';
    }
    public bool Is2Digits(int x)
    {
        bool isPositiveTwoDigits = x >= 10 && x <= 99;
        bool isNegativeTwoDigits = x <= -10 && x >= -99;

        return isPositiveTwoDigits || isNegativeTwoDigits;
    }
    public bool IsInRange(int a, int b, int num)
    {
        int min = Math.Min(a, b);
        int max = Math.Max(a, b);

        return num >= min && num <= max;
    }
    public bool IsEqual(int a, int b, int c)
    {
        return a == b && b == c;
    }
    public int Abs(int x)
    {
        if (x < 0)
        {
            return -x;
        }

        return x;
    }
    public bool Is35(int x)
    {
        bool isDivisibleBy3 = x % 3 == 0;
        bool isDivisibleBy5 = x % 5 == 0;

        if (isDivisibleBy3 && isDivisibleBy5)
        {
            return false;
        }

        return isDivisibleBy3 || isDivisibleBy5;
    }
    public int Max3(int x, int y, int z)
    {
        int max = x;

        if (y > max)
        {
            max = y;
        }

        if (z > max)
        {
            max = z;
        }

        return max;
    }
    public int Sum2(int x, int y)
    {
        int sum = x + y;

        if (sum >= 10 && sum <= 19)
        {
            return 20;
        }

        return sum;
    }
    public string Day(int x)
    {
        switch (x)
        {
            case 1:
                return "понедельник";
            case 2:
                return "вторник";
            case 3:
                return "среда";
            case 4:
                return "четверг";
            case 5:
                return "пятница";
            case 6:
                return "суббота";
            case 7:
                return "воскресенье";
            default:
                return "это не день недели";
        }
    }
    public string ListNums(int x)
    {
        StringBuilder result = new("0");

        for (int i = 1; i <= x; i++)
        {
            result.Append(' ').Append(i);
        }

        return result.ToString();
    }
    public string Chet(int x)
    {
        StringBuilder result = new("0");

        for (int i = 2; i <= x; i += 2)
        {
            result.Append(' ').Append(i);
        }

        return result.ToString();
    }
    public int NumLen(long x)
    {
        if (x == 0)
        {
            return 1;
        }

        int count = 0;

        while (x > 0)
        {
            count++;
            x /= 10;
        }

        return count;
    }
    public void Square(int x)
    {
        for (int row = 0; row < x; row++)
        {
            for (int column = 0; column < x; column++)
            {
                Console.Write('*');
            }

            Console.WriteLine();
        }
    }
    public void RightTriangle(int x)
    {
        for (int row = 1; row <= x; row++)
        {
            for (int space = 0; space < x - row; space++)
            {
                Console.Write(' ');
            }

            for (int star = 0; star < row; star++)
            {
                Console.Write('*');
            }

            Console.WriteLine();
        }
    }

    public int FindFirst(int[] arr, int x)
    {
        ArgumentNullException.ThrowIfNull(arr);

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == x)
            {
                return i;
            }
        }

        return -1;
    }
    public int MaxAbs(int[] arr)
    {
        ArgumentNullException.ThrowIfNull(arr);

        if (arr.Length == 0)
        {
            throw new ArgumentException("Массив не должен быть пустым.", nameof(arr));
        }

        int result = arr[0];

        for (int i = 1; i < arr.Length; i++)
        {
            if (Math.Abs((long)arr[i]) > Math.Abs((long)result))
            {
                result = arr[i];
            }
        }

        return result;
    }
    public int[] Add(int[] arr, int[] ins, int pos)
    {
        ArgumentNullException.ThrowIfNull(arr);
        ArgumentNullException.ThrowIfNull(ins);

        if (pos < 0 || pos > arr.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(pos), "Позиция вне границ массива.");
        }

        int[] result = new int[arr.Length + ins.Length];

        for (int i = 0; i < pos; i++)
        {
            result[i] = arr[i];
        }

        for (int i = 0; i < ins.Length; i++)
        {
            result[pos + i] = ins[i];
        }

        for (int i = pos; i < arr.Length; i++)
        {
            result[ins.Length + i] = arr[i];
        }

        return result;
    }
    public int[] ReverseBack(int[] arr)
    {
        ArgumentNullException.ThrowIfNull(arr);

        int[] result = new int[arr.Length];

        for (int i = 0; i < arr.Length; i++)
        {
            result[i] = arr[arr.Length - 1 - i];
        }

        return result;
    }
    public int[] FindAll(int[] arr, int x)
    {
        ArgumentNullException.ThrowIfNull(arr);

        int count = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == x)
            {
                count++;
            }
        }

        int[] result = new int[count];
        int index = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == x)
            {
                result[index] = i;
                index++;
            }
        }

        return result;
    }
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        LabWork lab = new();
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("===== Лабораторная работа №1 =====");
            Console.WriteLine("1. Задание 1. Методы");
            Console.WriteLine("2. Задание 2. Условия");
            Console.WriteLine("3. Задание 3. Циклы");
            Console.WriteLine("4. Задание 4. Массивы");
            Console.WriteLine("0. Выход");

            int choice = ReadInt("Выберите задание", 0, 4);

            switch (choice)
            {
                case 1:
                    lab.RunAssignment1();
                    break;
                case 2:
                    lab.RunAssignment2();
                    break;
                case 3:
                    lab.RunAssignment3();
                    break;
                case 4:
                    lab.RunAssignment4();
                    break;
                default:
                    isRunning = false;
                    Console.WriteLine("Работа завершена.");
                    break;
            }
        }
    }
    private void RunAssignment1()
    {
        bool isActive = true;

        while (isActive)
        {
            Console.WriteLine();
            Console.WriteLine("--- Задание 1. Методы ---");
            Console.WriteLine("1. Дробная часть");
            Console.WriteLine("3. Букву в число");
            Console.WriteLine("5. Двузначное");
            Console.WriteLine("7. Диапазон");
            Console.WriteLine("9. Равенство");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Выберите задачу", 0, 9);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    RunFraction();
                    break;
                case 3:
                    RunCharToNum();
                    break;
                case 5:
                    RunIs2Digits();
                    break;
                case 7:
                    RunIsInRange();
                    break;
                case 9:
                    RunIsEqual();
                    break;
                case 0:
                    isActive = false;
                    break;
                default:
                    Console.WriteLine("Такой задачи в варианте нет.");
                    break;
            }
        }
    }
    private void RunAssignment2()
    {
        bool isActive = true;

        while (isActive)
        {
            Console.WriteLine();
            Console.WriteLine("--- Задание 2. Условия ---");
            Console.WriteLine("1. Модуль числа");
            Console.WriteLine("3. Тридцать пять");
            Console.WriteLine("5. Тройной максимум");
            Console.WriteLine("7. Двойная сумма");
            Console.WriteLine("9. День недели");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Выберите задачу", 0, 9);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    RunAbs();
                    break;
                case 3:
                    RunIs35();
                    break;
                case 5:
                    RunMax3();
                    break;
                case 7:
                    RunSum2();
                    break;
                case 9:
                    RunDay();
                    break;
                case 0:
                    isActive = false;
                    break;
                default:
                    Console.WriteLine("Такой задачи в варианте нет.");
                    break;
            }
        }
    }
    private void RunAssignment3()
    {
        bool isActive = true;

        while (isActive)
        {
            Console.WriteLine();
            Console.WriteLine("--- Задание 3. Циклы ---");
            Console.WriteLine("1. Числа подряд");
            Console.WriteLine("3. Чётные числа");
            Console.WriteLine("5. Длина числа");
            Console.WriteLine("7. Квадрат");
            Console.WriteLine("9. Правый треугольник");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Выберите задачу", 0, 9);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    RunListNums();
                    break;
                case 3:
                    RunChet();
                    break;
                case 5:
                    RunNumLen();
                    break;
                case 7:
                    RunSquare();
                    break;
                case 9:
                    RunRightTriangle();
                    break;
                case 0:
                    isActive = false;
                    break;
                default:
                    Console.WriteLine("Такой задачи в варианте нет.");
                    break;
            }
        }
    }
    private void RunAssignment4()
    {
        bool isActive = true;

        while (isActive)
        {
            Console.WriteLine();
            Console.WriteLine("--- Задание 4. Массивы ---");
            Console.WriteLine("1. Поиск первого значения");
            Console.WriteLine("3. Поиск максимального по модулю");
            Console.WriteLine("5. Добавление массива в массив");
            Console.WriteLine("7. Возвратный реверс");
            Console.WriteLine("9. Все вхождения");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Выберите задачу", 0, 9);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    RunFindFirst();
                    break;
                case 3:
                    RunMaxAbs();
                    break;
                case 5:
                    RunAdd();
                    break;
                case 7:
                    RunReverseBack();
                    break;
                case 9:
                    RunFindAll();
                    break;
                case 0:
                    isActive = false;
                    break;
                default:
                    Console.WriteLine("Такой задачи в варианте нет.");
                    break;
            }
        }
    }
    private void RunFraction()
    {
        Console.WriteLine("--- Дробная часть ---");
        double x = ReadDouble("Введите число", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {Fraction(x).ToString("0.#########", RuCulture)}");
    }
    private void RunCharToNum()
    {
        Console.WriteLine("--- Букву в число ---");
        char x = ReadDigit("Введите цифру");

        Console.WriteLine($"Результат: {CharToNum(x)}");
    }
    private void RunIs2Digits()
    {
        Console.WriteLine("--- Двузначное ---");
        int x = ReadInt("Введите целое число", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {Is2Digits(x)}");
    }
    private void RunIsInRange()
    {
        Console.WriteLine("--- Диапазон ---");
        int a = ReadInt("Граница a", MinNumber, MaxNumber);
        int b = ReadInt("Граница b", MinNumber, MaxNumber);
        int num = ReadInt("Число num", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {IsInRange(a, b, num)}");
    }
    private void RunIsEqual()
    {
        Console.WriteLine("--- Равенство ---");
        int a = ReadInt("a", MinNumber, MaxNumber);
        int b = ReadInt("b", MinNumber, MaxNumber);
        int c = ReadInt("c", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {IsEqual(a, b, c)}");
    }
    private void RunAbs()
    {
        Console.WriteLine("--- Модуль числа ---");
        int x = ReadInt("Введите целое число", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {Abs(x)}");
    }
    private void RunIs35()
    {
        Console.WriteLine("--- Тридцать пять ---");
        int x = ReadInt("Введите целое число", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {Is35(x)}");
    }
    private void RunMax3()
    {
        Console.WriteLine("--- Тройной максимум ---");
        int x = ReadInt("x", MinNumber, MaxNumber);
        int y = ReadInt("y", MinNumber, MaxNumber);
        int z = ReadInt("z", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {Max3(x, y, z)}");
    }
    private void RunSum2()
    {
        Console.WriteLine("--- Двойная сумма ---");
        int x = ReadInt("x", MinNumber, MaxNumber);
        int y = ReadInt("y", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {Sum2(x, y)}");
    }
    private void RunDay()
    {
        Console.WriteLine("--- День недели ---");
        int x = ReadInt("Введите номер дня недели", MinNumber, MaxNumber);

        Console.WriteLine($"Результат: {Day(x)}");
    }
    private void RunListNums()
    {
        Console.WriteLine("--- Числа подряд ---");
        int x = ReadInt("Введите x", 0, MaxListLimit);

        Console.WriteLine($"Результат: {ListNums(x)}");
    }
    private void RunChet()
    {
        Console.WriteLine("--- Чётные числа ---");
        int x = ReadInt("Введите x", 0, MaxListLimit);

        Console.WriteLine($"Результат: {Chet(x)}");
    }
    private void RunNumLen()
    {
        Console.WriteLine("--- Длина числа ---");
        long x = ReadLong("Введите неотрицательное число", 0, long.MaxValue);

        Console.WriteLine($"Результат: {NumLen(x)}");
    }
    private void RunSquare()
    {
        Console.WriteLine("--- Квадрат ---");
        int x = ReadInt("Введите размер квадрата", 1, MaxFigureSize);

        Square(x);
    }

    private void RunRightTriangle()
    {
        Console.WriteLine("--- Правый треугольник ---");
        int x = ReadInt("Введите высоту треугольника", 1, MaxFigureSize);

        RightTriangle(x);
    }
    private void RunFindFirst()
    {
        Console.WriteLine("--- Поиск первого значения ---");
        int[] arr = ReadArray("arr");
        int x = ReadInt("Искомое число x", MinElement, MaxElement);

        Console.WriteLine($"Результат: {FindFirst(arr, x)}");
    }

    private void RunMaxAbs()
    {
        Console.WriteLine("--- Поиск максимального по модулю ---");
        int[] arr = ReadArray("arr");

        Console.WriteLine($"Результат: {MaxAbs(arr)}");
    }

    private void RunAdd()
    {
        Console.WriteLine("--- Добавление массива в массив ---");
        int[] arr = ReadArray("arr");
        int[] ins = ReadArray("ins");
        int pos = ReadInt("Позиция вставки pos", 0, arr.Length);

        Console.WriteLine($"Результат: {FormatArray(Add(arr, ins, pos))}");
    }

    private void RunReverseBack()
    {
        Console.WriteLine("--- Возвратный реверс ---");
        int[] arr = ReadArray("arr");

        Console.WriteLine($"Исходный массив: {FormatArray(arr)}");
        Console.WriteLine($"Результат: {FormatArray(ReverseBack(arr))}");
    }

    private void RunFindAll()
    {
        Console.WriteLine("--- Все вхождения ---");
        int[] arr = ReadArray("arr");
        int x = ReadInt("Искомое число x", MinElement, MaxElement);

        Console.WriteLine($"Результат: {FormatArray(FindAll(arr, x))}");
    }
    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}]: ");
            string? line = Console.ReadLine();

            if (int.TryParse(line, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
        }
    }
    private static long ReadLong(string prompt, long min, long max)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}]: ");
            string? line = Console.ReadLine();

            if (long.TryParse(line, out long value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
        }
    }
    private static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}]: ");
            string? line = Console.ReadLine();

            if (line != null)
            {
                line = line.Trim().Replace('.', ',');

                if (double.TryParse(line, NumberStyles.Float, RuCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }
            }

            Console.WriteLine($"Ошибка: введите число от {min} до {max}.");
        }
    }
    private static char ReadDigit(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} ['0'..'9']: ");
            string? line = Console.ReadLine();

            if (line != null && line.Length == 1 && line[0] >= '0' && line[0] <= '9')
            {
                return line[0];
            }

            Console.WriteLine("Ошибка: введите ровно одну цифру от 0 до 9.");
        }
    }
    private static int[] ReadArray(string name)
    {
        int length = ReadInt($"Количество элементов массива {name}", 1, MaxArrayLength);
        int[] result = new int[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = ReadInt($"{name}[{i}]", MinElement, MaxElement);
        }

        return result;
    }
    private static string FormatArray(int[] arr)
    {
        return $"[{string.Join(", ", arr)}]";
    }
}
