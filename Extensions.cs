/// <summary>
/// Расширяющие методы для строк.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом. Регистр букв не учитывается.
    /// Для определения палиндрома используются только свойство <c>Length</c> и индексатор;
    /// встроенные методы переворота и сравнения строк не применяются.
    /// </summary>
    /// <param name="text">Проверяемая строка.</param>
    /// <returns><c>true</c>, если строка читается одинаково в обе стороны; иначе <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Строка равна <c>null</c>.</exception>
    public static bool IsPalindrome(this string text)
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        int left = 0;
        int right = text.Length - 1;

        while (left < right)
        {
            if (ToLower(text[left]) != ToLower(text[right]))
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    /// <summary>
    /// Приводит латинскую или русскую заглавную букву к строчной.
    /// Реализовано вручную, без использования встроенных методов преобразования.
    /// </summary>
    /// <param name="c">Исходный символ.</param>
    /// <returns>Строчная буква или исходный символ, если он не является заглавной буквой.</returns>
    private static char ToLower(char c)
    {
        if (c >= 'A' && c <= 'Z')
        {
            return (char)(c + ('a' - 'A'));
        }

        if (c >= 'А' && c <= 'Я')
        {
            return (char)(c + ('а' - 'А'));
        }

        if (c == 'Ё')
        {
            return 'ё';
        }

        return c;
    }
}

/// <summary>
/// Расширяющие методы для коллекций.
/// </summary>
public static class CollectionExtensions
{
    /// <summary>
    /// Вычисляет сумму только чётных чисел списка.
    /// </summary>
    /// <param name="numbers">Список целых чисел.</param>
    /// <returns>Сумма чётных элементов списка.</returns>
    /// <exception cref="ArgumentNullException">Список равен <c>null</c>.</exception>
    /// <exception cref="OverflowException">Сумма не помещается в тип <c>int</c>.</exception>
    public static int SumEven(this List<int> numbers)
    {
        if (numbers == null)
        {
            throw new ArgumentNullException(nameof(numbers));
        }

        long sum = 0;
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }

        // Сумма накапливается в long; checked-приведение выбрасывает OverflowException,
        // если итог не помещается в int, вместо молчаливого переполнения.
        return checked((int)sum);
    }
}
