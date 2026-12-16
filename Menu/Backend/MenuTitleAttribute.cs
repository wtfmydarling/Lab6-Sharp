/// <summary>
/// Атрибут, задающий заголовок пункта меню для метода действия.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class MenuTitleAttribute : Attribute
{
    private readonly string _title;

    /// <summary>
    /// Заголовок пункта меню.
    /// </summary>
    public string Title
    {
        get { return _title; }
    }

    /// <summary>
    /// Создаёт атрибут с указанным заголовком.
    /// </summary>
    /// <param name="title">Текст заголовка пункта меню.</param>
    public MenuTitleAttribute(string title)
    {
        _title = title;
    }
}
