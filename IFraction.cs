/// <summary>
/// Интерфейс для работы с дробью: получение вещественного значения
/// и установка числителя и знаменателя.
/// </summary>
public interface IFraction
{
    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Результат деления числителя на знаменатель.</returns>
    double GetValue();

    /// <summary>
    /// Устанавливает числитель дроби.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    void SetNumerator(int numerator);

    /// <summary>
    /// Устанавливает знаменатель дроби.
    /// </summary>
    /// <param name="denominator">Новый знаменатель; не может быть равен нулю.</param>
    /// <exception cref="ArgumentException">Знаменатель равен нулю.</exception>
    void SetDenominator(int denominator);
}
