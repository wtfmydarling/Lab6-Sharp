using System.Reflection;

/// <summary>
/// Пункт меню: заголовок и действие, которое нужно выполнить.
/// </summary>
public readonly struct MenuItem
{
    /// <summary>
    /// Заголовок пункта меню.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Действие, выполняемое при выборе пункта.
    /// </summary>
    public Action Callback { get; }

    /// <summary>
    /// Создаёт пункт меню по действию. Заголовок берётся из атрибута
    /// <see cref="MenuTitleAttribute"/> или из имени метода.
    /// </summary>
    /// <param name="action">Действие пункта меню.</param>
    public MenuItem(Action action)
    {
        Callback = action;
        Title = action.Method.GetCustomAttribute<MenuTitleAttribute>()?.Title
            ?? action.Method.Name;
    }

    /// <summary>
    /// Создаёт пункт меню по действию.
    /// </summary>
    /// <param name="action">Действие пункта меню.</param>
    /// <returns>Новый пункт меню.</returns>
    public static MenuItem FromAction(Action action)
    {
        return new MenuItem(action);
    }
}
