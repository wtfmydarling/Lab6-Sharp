/// <summary>
/// Вспомогательные методы для работы с мяукающими объектами.
/// </summary>
public static class MeowHelper
{
    /// <summary>
    /// Вызывает мяуканье у каждого объекта из набора по одному разу.
    /// </summary>
    /// <param name="meowers">Набор мяукающих объектов.</param>
    /// <exception cref="ArgumentNullException">Набор равен <c>null</c>.</exception>
    public static void MeowAll(IEnumerable<IMeowing> meowers)
    {
        MeowAll(meowers, 1);
    }

    /// <summary>
    /// Вызывает мяуканье у каждого объекта из набора указанное число раз.
    /// </summary>
    /// <param name="meowers">Набор мяукающих объектов.</param>
    /// <param name="times">Количество повторений; должно быть больше нуля.</param>
    /// <exception cref="ArgumentNullException">Набор равен <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Количество повторений меньше единицы.</exception>
    public static void MeowAll(IEnumerable<IMeowing> meowers, int times)
    {
        if (meowers == null)
        {
            throw new ArgumentNullException(nameof(meowers));
        }

        if (times < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(times),
                "Количество повторений должно быть больше нуля.");
        }

        for (int i = 0; i < times; i++)
        {
            foreach (IMeowing meower in meowers)
            {
                meower.meow();
            }
        }
    }
}
