/// <summary>
/// Студент — произвольный класс, реализующий интерфейс <see cref="IMeowing"/>.
/// Вместо мяуканья жалуется на учёбу.
/// </summary>
public sealed class Student : IMeowing
{
    private static readonly string[] _phrases =
    [
        "я хочу спать...",
        "я устал...",
        "поставьте высокий балл, пожалуйста..."
    ];

    private static int _nextPhraseIndex;

    /// <summary>
    /// Имя студента.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Создаёт студента с указанным именем.
    /// </summary>
    /// <param name="name">Имя студента.</param>
    /// <exception cref="ArgumentException">Имя пустое или состоит из пробелов.</exception>
    public Student(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя студента не может быть пустым.", nameof(name));
        }

        Name = name.Trim();
    }

    /// <summary>
    /// Возвращает текстовое представление студента.
    /// </summary>
    /// <returns>Строка вида "студент: Имя".</returns>
    public override string ToString()
    {
        return $"студент: {Name}";
    }

    /// <summary>
    /// Издаёт "мяуканье" — по очереди выводит жалобы студента.
    /// </summary>
    public void meow()
    {
        string phrase = _phrases[_nextPhraseIndex];
        _nextPhraseIndex = (_nextPhraseIndex + 1) % _phrases.Length;
        Console.WriteLine($"{Name}: {phrase}");
    }
}
