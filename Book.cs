/// <summary>
/// Книга с названием, автором и годом издания.
/// </summary>
public sealed class Book
{
    /// <summary>
    /// Название книги.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Автор книги.
    /// </summary>
    public string Author { get; }

    /// <summary>
    /// Год издания книги.
    /// </summary>
    public int Year { get; }

    /// <summary>
    /// Создаёт книгу с указанными характеристиками.
    /// </summary>
    /// <param name="title">Название книги.</param>
    /// <param name="author">Автор книги.</param>
    /// <param name="year">Год издания.</param>
    /// <exception cref="ArgumentException">Название или автор пусты.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Год издания не положительный или находится в будущем.</exception>
    public Book(string title, string author, int year)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название книги не может быть пустым.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Автор книги не может быть пустым.", nameof(author));
        }

        if (year <= 0 || year > DateTime.Now.Year + 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(year),
                "Год издания должен быть положительным и не находиться в далёком будущем.");
        }

        Title = title.Trim();
        Author = author.Trim();
        Year = year;
    }

    /// <summary>
    /// Возвращает текстовое представление книги.
    /// </summary>
    /// <returns>Строка вида «Название — Автор, Год».</returns>
    public override string ToString()
    {
        return $"{Title} — {Author}, {Year}";
    }
}
