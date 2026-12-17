/// <summary>
/// Консольная обёртка над меню: отображение пунктов, чтение выбора пользователя
/// и запуск соответствующего действия.
/// </summary>
public sealed class MenuTUI
{
    private readonly Menu _menuBackend;

    /// <summary>
    /// Определяет, повторяется ли меню после выполнения действия.
    /// Если <c>true</c>, пользователю предлагается продолжить работу.
    /// </summary>
    public bool Infinite { get; set; } = true;

    /// <summary>
    /// Создаёт меню из набора действий.
    /// </summary>
    /// <param name="items">Действия, которые будут пунктами меню.</param>
    public MenuTUI(params Action[] items)
    {
        _menuBackend = new Menu(items);
    }

    /// <summary>
    /// Добавляет новое действие в конец меню.
    /// </summary>
    /// <param name="action">Добавляемое действие.</param>
    public void AddAction(Action action)
    {
        _menuBackend.AddAction(action);
    }

    /// <summary>
    /// Выводит список пунктов меню и пункт выхода.
    /// </summary>
    public void ShowActions()
    {
        int i = 1;
        foreach (MenuItem item in _menuBackend.Items)
        {
            Console.WriteLine($"{i} - {item.Title}");
            i++;
        }

        Console.WriteLine("\n0 - Exit");
    }

    /// <summary>
    /// Запускает цикл меню: показывает пункты, читает номер действия
    /// и выполняет выбранное действие до выхода пользователя.
    /// </summary>
    public void Run()
    {
        do
        {
            Console.WriteLine("Actions:");
            ShowActions();

            Console.Write("Please, select task: ");
            int input;
            while (!int.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Incorrect input! Please try again!");
            }

            if (input == 0)
            {
                break;
            }

            if (!_menuBackend.ExecAction(input - 1))
            {
                Console.WriteLine("There is no task with this number!");
            }

            if (Infinite)
            {
                Console.Write("Do you want to try again? (y/n): ");
                char decision;
                while (!char.TryParse(Console.ReadLine(), out decision)
                    || !(decision == 'y' || decision == 'n'))
                {
                    Console.WriteLine("Incorrect input! Please try again!");
                }

                if (decision == 'n')
                {
                    break;
                }
            }
        } while (Infinite);

        Console.Clear();
    }
}
