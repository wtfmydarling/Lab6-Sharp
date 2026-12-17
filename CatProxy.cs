/// <summary>
/// Прокси-класс (шаблон «Заместитель») для мяукающего объекта.
/// Реализует тот же интерфейс <see cref="IMeowing"/>, что и реальный субъект,
/// делегирует вызов <see cref="meow"/> исходному объекту и подсчитывает
/// количество вызовов, не изменяя класс <see cref="Cat"/>.
/// </summary>
public sealed class CatProxy : IMeowing
{
    private readonly IMeowing _inner;

    /// <summary>
    /// Количество вызовов <see cref="meow"/>, прошедших через прокси.
    /// </summary>
    public int MeowCount { get; private set; }

    /// <summary>
    /// Создаёт прокси над указанным мяукающим объектом.
    /// </summary>
    /// <param name="inner">Реальный субъект — объект, мяуканье которого нужно подсчитывать.</param>
    /// <exception cref="ArgumentNullException">Объект равен <c>null</c>.</exception>
    public CatProxy(IMeowing inner)
    {
        if (inner == null)
        {
            throw new ArgumentNullException(nameof(inner));
        }

        _inner = inner;
    }

    /// <summary>
    /// Делегирует мяуканье реальному субъекту и увеличивает счётчик вызовов на единицу.
    /// </summary>
    public void meow()
    {
        _inner.meow();
        MeowCount++;
    }
}
