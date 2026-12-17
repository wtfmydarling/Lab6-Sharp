/// <summary>
/// Лабораторная работа №6: делегаты, расширяющие методы, анонимные типы,
/// интерфейсы и шаблоны ООП.
/// </summary>
public sealed class Lab6 : ILab
{
    private static readonly Random _random = new();

    /// <summary>
    /// Возвращает все действия лабораторной работы в порядке пунктов меню.
    /// </summary>
    /// <returns>Массив действий.</returns>
    public Action[] AllActions()
    {
        return
        [
            Task1Delegates,
            Task1Calculate,
            Task2IsPalindrome,
            Task2SumEven,
            Task3BookAnonymous,
            Task3AnonymousArray,
            Task4Cat,
            Task4MeowAll,
            Task4CountMeows,
            Task5Operations,
            Task5Equality,
            Task5Clone,
            Task5InterfaceAndCache
        ];
    }

    // ================= Task 1: delegates =================

    /// <summary>
    /// Задание 1.1: создаёт экземпляры делегата для сложения, вычитания
    /// и умножения и вызывает каждый из них.
    /// </summary>
    [MenuTitle("Task 1.1: delegate instances")]
    public void Task1Delegates()
    {
        MathOperation add = Calculator.Add;
        MathOperation subtract = Calculator.Subtract;
        MathOperation multiply = Calculator.Multiply;

        Console.WriteLine($"Add(10, 5) = {add(10, 5)}");
        Console.WriteLine($"Subtract(10, 5) = {subtract(10, 5)}");
        Console.WriteLine($"Multiply(10, 5) = {multiply(10, 5)}");
    }

    /// <summary>
    /// Задание 1.2: читает два числа и передаёт выбранную операцию
    /// в метод <see cref="Calculator.Calculate"/> как делегат.
    /// </summary>
    [MenuTitle("Task 1.2: delegate as parameter")]
    public void Task1Calculate()
    {
        int a = ReadInt("Enter first number: ");
        int b = ReadInt("Enter second number: ");

        MathOperation? operation = null;
        while (operation == null)
        {
            int choice = ReadInt("Operation (1 - add, 2 - subtract, 3 - multiply): ");
            operation = choice switch
            {
                1 => Calculator.Add,
                2 => Calculator.Subtract,
                3 => Calculator.Multiply,
                _ => null
            };

            if (operation == null)
            {
                Console.WriteLine("There is no operation with this number!");
            }
        }

        int result = Calculator.Calculate(a, b, operation);
        Console.WriteLine($"Calculate({a}, {b}, {operation.Method.Name}) = {result}");
    }

    // ================= Task 2: extension methods =================

    /// <summary>
    /// Задание 2.1: проверяет строку на палиндром с помощью расширяющего метода
    /// <see cref="StringExtensions.IsPalindrome"/>.
    /// </summary>
    [MenuTitle("Task 2.1: string IsPalindrome")]
    public void Task2IsPalindrome()
    {
        Console.Write("Enter a string: ");
        string text = Console.ReadLine() ?? string.Empty;

        Console.WriteLine(text.IsPalindrome()
            ? "The string IS a palindrome."
            : "The string is NOT a palindrome.");
    }

    /// <summary>
    /// Задание 2.2: читает список целых чисел и находит сумму чётных элементов
    /// с помощью расширяющего метода <see cref="CollectionExtensions.SumEven"/>.
    /// </summary>
    [MenuTitle("Task 2.2: List<int> SumEven")]
    public void Task2SumEven()
    {
        List<int> numbers = ReadIntList("Enter integers (space separated): ");

        Console.WriteLine($"Your list: {string.Join(" ", numbers)}");
        Console.WriteLine($"Sum of even numbers: {numbers.SumEven()}");
    }

    // ================= Task 3: anonymous types =================

    /// <summary>
    /// Задание 3.1: создаёт книгу и анонимный объект только с названием и автором.
    /// </summary>
    [MenuTitle("Task 3.1: anonymous object from Book")]
    public void Task3BookAnonymous()
    {
        Book book = new("Мастер и Маргарита", "М. А. Булгаков", 1967);
        Console.WriteLine($"Book: {book}");

        var shortInfo = new { book.Title, book.Author };
        Console.WriteLine($"Anonymous object: Title = {shortInfo.Title}, Author = {shortInfo.Author}");
    }

    /// <summary>
    /// Задание 3.2: создаёт массив из пяти анонимных объектов-координат
    /// со случайными значениями X и Y и выводит их.
    /// </summary>
    [MenuTitle("Task 3.2: array of anonymous points")]
    public void Task3AnonymousArray()
    {
        var points = new[]
        {
            new { X = _random.Next(0, 101), Y = _random.Next(0, 101) },
            new { X = _random.Next(0, 101), Y = _random.Next(0, 101) },
            new { X = _random.Next(0, 101), Y = _random.Next(0, 101) },
            new { X = _random.Next(0, 101), Y = _random.Next(0, 101) },
            new { X = _random.Next(0, 101), Y = _random.Next(0, 101) }
        };

        for (int i = 0; i < points.Length; i++)
        {
            Console.WriteLine($"Point {i + 1}: X = {points[i].X}, Y = {points[i].Y}");
        }
    }

    // ================= Task 4: cat =================

    /// <summary>
    /// Задание 4.1: создаёт кота "Барсик", выводит его текстовое представление,
    /// затем кот мяукает один раз и три раза.
    /// </summary>
    [MenuTitle("Task 4.1: Barsik meows once and three times")]
    public void Task4Cat()
    {
        Cat barsik = new("Барсик");

        Console.WriteLine(barsik);
        barsik.meow();
        barsik.meow(3);
    }

    /// <summary>
    /// Задание 4.2: передаёт нескольких котов и произвольный класс
    /// <see cref="Student"/> в метод <see cref="MeowHelper.MeowAll(IEnumerable{IMeowing})"/>.
    /// </summary>
    [MenuTitle("Task 4.2: meow all (cats and students)")]
    public void Task4MeowAll()
    {
        // Клуб анонимных... типов
        IMeowing[] meowers =
        [
            new Cat("Мурзик"),
            new Cat("Васька"),
            new Student("Андрей"),
            new Student("Иван"),
            new Student("Пётр")
        ];

        Console.WriteLine($"Meowing objects: {meowers.Length}");
        MeowHelper.MeowAll(meowers);
    }

    /// <summary>
    /// Задание 4.3: подсчитывает мяуканья кота с помощью прокси-класса
    /// <see cref="CatProxy"/>, не изменяя класс <see cref="Cat"/>.
    /// </summary>
    [MenuTitle("Task 4.3: count cat meows")]
    public void Task4CountMeows()
    {
        Cat barsik = new("Барсик");
        CatProxy proxy = new(barsik);

        MeowHelper.MeowAll(new IMeowing[] { proxy }, 5);

        Console.WriteLine($"Кот мяукнул {proxy.MeowCount} раз.");
    }

    // ================= Task 5: fractions =================

    /// <summary>
    /// Задание 5.1: демонстрирует все арифметические операции над дробями
    /// и целыми числами, а также вычисляет (f1 + f2) / f3 - 5.
    /// </summary>
    [MenuTitle("Task 5.1: fraction operations")]
    public void Task5Operations()
    {
        Fraction f1 = new(1, 3);
        Fraction f2 = new(2, 3);
        Fraction f3 = new(2, 3);
        Fraction negative = new(1, -2);
        Fraction doubleNegative = new(-3, -4);
        int whole = 5;

        Console.WriteLine($"f1 = {f1}, f2 = {f2}, f3 = {f3}");
        Console.WriteLine($"Negative denominator: new Fraction(1, -2) = {negative}");
        Console.WriteLine($"Two negatives: new Fraction(-3, -4) = {doubleNegative}");
        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
        Console.WriteLine($"{f1} + {whole} = {f1 + whole}");
        Console.WriteLine($"{whole} - {f1} = {whole - f1}");
        Console.WriteLine($"{f1} * {whole} = {f1 * whole}");
        Console.WriteLine($"{whole} / {f2} = {whole / f2}");
        Console.WriteLine($"(f1 + f2) / f3 - {whole} = {(f1 + f2) / f3 - whole}");
    }

    /// <summary>
    /// Задание 5.2: сравнивает дроби по состоянию (числителю и знаменателю).
    /// </summary>
    [MenuTitle("Task 5.2: fraction equality")]
    public void Task5Equality()
    {
        Fraction a = new(1, 2);
        Fraction b = new(1, 2);
        Fraction c = new(2, 3);

        Console.WriteLine($"a = {a}, b = {b}, c = {c}");
        Console.WriteLine($"a.Equals(b) = {a.Equals(b)}");
        Console.WriteLine($"a.Equals(c) = {a.Equals(c)}");
        Console.WriteLine($"a == b: {a == b}");
        Console.WriteLine($"a != c: {a != c}");
    }

    /// <summary>
    /// Задание 5.3: клонирует дробь и показывает, что копия не зависит от оригинала.
    /// </summary>
    [MenuTitle("Task 5.3: fraction cloning")]
    public void Task5Clone()
    {
        Fraction original = new(3, 7);
        ICloneable cloneable = original;
        Fraction clone = (Fraction)cloneable.Clone();

        Console.WriteLine($"Original: {original}");
        Console.WriteLine($"Clone:    {clone}");
        Console.WriteLine($"ReferenceEquals(original, clone): {ReferenceEquals(original, clone)}");

        clone.SetNumerator(5);
        Console.WriteLine($"After clone.SetNumerator(5): original = {original}, clone = {clone}");
    }

    /// <summary>
    /// Задание 5.4: демонстрирует интерфейс <see cref="IFraction"/>
    /// и кэширующую версию дроби <see cref="CachedFraction"/>.
    /// </summary>
    [MenuTitle("Task 5.4: IFraction and cached value")]
    public void Task5InterfaceAndCache()
    {
        IFraction plain = new Fraction(1, 3);
        Console.WriteLine($"IFraction: value = {plain.GetValue():F6}");

        plain.SetNumerator(2);
        Console.WriteLine($"After SetNumerator(2): value = {plain.GetValue():F6}");

        plain.SetDenominator(5);
        Console.WriteLine($"After SetDenominator(5): value = {plain.GetValue():F6}");

        CachedFraction cached = new(1, 3);
        Console.WriteLine($"Cached: value = {cached.GetValue():F6}, calculations = {cached.ValueComputations}, is cached = {cached.IsValueCached}");
        Console.WriteLine($"Cached: value = {cached.GetValue():F6}, calculations = {cached.ValueComputations}, is cached = {cached.IsValueCached}");

        cached.SetNumerator(2);
        Console.WriteLine($"After SetNumerator(2): value = {cached.GetValue():F6}, calculations = {cached.ValueComputations}, is cached = {cached.IsValueCached}");
    }

    // ================= Helpers =================

    /// <summary>
    /// Читает целое число с консоли, повторяя запрос при ошибке ввода.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённое целое число.</returns>
    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);

        int value;
        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }

        return value;
    }

    /// <summary>
    /// Читает список целых чисел, разделённых пробелами, проверяя корректность ввода.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Список введённых чисел.</returns>
    private static List<int> ReadIntList(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;

            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                Console.WriteLine("Please enter at least one number!");
                continue;
            }

            List<int> numbers = new(parts.Length);
            bool valid = true;

            foreach (string part in parts)
            {
                if (!int.TryParse(part, out int number))
                {
                    Console.WriteLine($"'{part}' is not an integer! Please try again.");
                    valid = false;
                    break;
                }

                numbers.Add(number);
            }

            if (valid)
            {
                return numbers;
            }
        }
    }
}
