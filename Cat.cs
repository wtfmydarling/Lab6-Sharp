/// <summary>
/// Кот с именем, умеющий мяукать.
/// </summary>
public class Cat : IMeowing
{
    /// <summary>
    /// Имя кота.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Создаёт кота с указанным именем.
    /// </summary>
    /// <param name="name">Имя кота.</param>
    /// <exception cref="ArgumentException">Имя пустое или состоит из пробелов.</exception>
    public Cat(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя кота не может быть пустым.", nameof(name));
        }

        Name = name.Trim();
    }

    /// <summary>
    /// Возвращает текстовое представление кота.
    /// </summary>
    /// <returns>Строка вида «кот: Имя».</returns>
    public override string ToString()
    {
        return $"кот: {Name}";
    }

    /// <summary>
    /// Мяукает один раз. На экран выводится «Имя: мяу!».
    /// </summary>
    public void meow()
    {
        Console.WriteLine($"{Name}: мяу!");
    }

    /// <summary>
    /// Мяукает заданное количество раз. На экран выводится «Имя: мяу-мяу-…-мяу!».
    /// </summary>
    /// <param name="times">Количество мяуканий; должно быть больше нуля.</param>
    /// <exception cref="ArgumentOutOfRangeException">Количество мяуканий меньше единицы.</exception>
    public void meow(int times)
    {
        if (times < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(times),
                "Количество мяуканий должно быть больше нуля.");
        }

        Console.WriteLine($"{Name}: {string.Join("-", Enumerable.Repeat("мяу", times))}!");
    }
}
