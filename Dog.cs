/// <summary>
/// Собака — произвольный класс, реализующий интерфейс <see cref="IMeowing"/>.
/// Используется для проверки метода, принимающего любые мяукающие объекты.
/// </summary>
public sealed class Dog : IMeowing
{
    /// <summary>
    /// Кличка собаки.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Создаёт собаку с указанной кличкой.
    /// </summary>
    /// <param name="name">Кличка собаки.</param>
    /// <exception cref="ArgumentException">Кличка пустая или состоит из пробелов.</exception>
    public Dog(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Кличка собаки не может быть пустой.", nameof(name));
        }

        Name = name.Trim();
    }

    /// <summary>
    /// Издаёт звук. Несмотря на название метода, собака лает: «Имя: гав!».
    /// </summary>
    public void meow()
    {
        Console.WriteLine($"{Name}: гав!");
    }
}
