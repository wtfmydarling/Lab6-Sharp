/// <summary>
/// Модель меню: хранит пункты и выполняет действие по индексу.
/// </summary>
public sealed class Menu
{
    /// <summary>
    /// Список пунктов меню.
    /// </summary>
    public List<MenuItem> Items { get; }

    /// <summary>
    /// Создаёт меню из набора действий.
    /// </summary>
    /// <param name="items">Действия, преобразуемые в пункты меню.</param>
    public Menu(params Action[] items)
    {
        Items = new List<MenuItem>(Array.ConvertAll(items, MenuItem.FromAction));
    }

    /// <summary>
    /// Добавляет действие в конец списка пунктов.
    /// </summary>
    /// <param name="callback">Добавляемое действие.</param>
    public void AddAction(Action callback)
    {
        Items.Add(new MenuItem(callback));
    }

    /// <summary>
    /// Выполняет действие по указанному индексу.
    /// </summary>
    /// <param name="index">Индекс пункта меню, начиная с нуля.</param>
    /// <returns><c>true</c>, если пункт существует и действие выполнено; иначе <c>false</c>.</returns>
    public bool ExecAction(int index)
    {
        if (index >= Items.Count || index < 0)
        {
            return false;
        }

        Items[index].Callback();
        return true;
    }
}
