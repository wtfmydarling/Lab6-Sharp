namespace Lab6_Sharp;

/// <summary>
/// Точка входа программы лабораторной работы №6.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Создаёт объект лабораторной работы и запускает консольное меню.
    /// </summary>
    /// <param name="args">Аргументы командной строки (не используются).</param>
    private static void Main(string[] args)
    {
        ILab lab = new Lab6();
        MenuTUI menu = new(lab.AllActions());

        menu.Run();
    }
}
