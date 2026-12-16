/// <summary>
/// Дробь, кэширующая вычисление вещественного значения.
/// Кэш сбрасывается при изменении числителя или знаменателя.
/// </summary>
public sealed class CachedFraction : Fraction
{
    private double? _cachedValue;

    /// <summary>
    /// Показывает, содержит ли объект закэшированное значение.
    /// </summary>
    public bool IsValueCached
    {
        get { return _cachedValue.HasValue; }
    }

    /// <summary>
    /// Количество фактических вычислений вещественного значения.
    /// </summary>
    public int ValueComputations { get; private set; }

    /// <summary>
    /// Создаёт кэширующую дробь с указанными числителем и знаменателем.
    /// </summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель; не может быть равен нулю.</param>
    /// <exception cref="ArgumentException">Знаменатель равен нулю.</exception>
    public CachedFraction(int numerator, int denominator)
        : base(numerator, denominator)
    {
    }

    /// <summary>
    /// Возвращает вещественное значение дроби, вычисляя его только при необходимости.
    /// </summary>
    /// <returns>Закэшированное или вычисленное значение дроби.</returns>
    public override double GetValue()
    {
        if (!_cachedValue.HasValue)
        {
            _cachedValue = base.GetValue();
            ValueComputations++;
        }

        return _cachedValue.Value;
    }

    /// <summary>
    /// Устанавливает числитель и сбрасывает кэш вещественного значения.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public override void SetNumerator(int numerator)
    {
        base.SetNumerator(numerator);
        _cachedValue = null;
    }

    /// <summary>
    /// Устанавливает знаменатель и сбрасывает кэш вещественного значения.
    /// </summary>
    /// <param name="denominator">Новый знаменатель; не может быть равен нулю.</param>
    /// <exception cref="ArgumentException">Знаменатель равен нулю.</exception>
    public override void SetDenominator(int denominator)
    {
        base.SetDenominator(denominator);
        _cachedValue = null;
    }
}
