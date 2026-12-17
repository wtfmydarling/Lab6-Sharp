/// <summary>
/// Обыкновенная дробь с целым числителем и положительным знаменателем.
/// Конструктор сохраняет переданные значения, перенося знак отрицательного
/// знаменателя в числитель. Результаты арифметических операций сокращаются.
/// </summary>
public class Fraction : IFraction, ICloneable, IEquatable<Fraction>
{
    private int _numerator;
    private int _denominator;

    /// <summary>
    /// Числитель дроби.
    /// </summary>
    public int Numerator
    {
        get { return _numerator; }
    }

    /// <summary>
    /// Знаменатель дроби. Всегда положительный.
    /// </summary>
    public int Denominator
    {
        get { return _denominator; }
    }

    /// <summary>
    /// Создаёт дробь с указанными числителем и знаменателем.
    /// Отрицательный знаменатель переносит знак в числитель.
    /// </summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель; не может быть равен нулю.</param>
    /// <exception cref="ArgumentException">Знаменатель равен нулю.</exception>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));
        }

        _numerator = numerator;
        _denominator = denominator;
        NormalizeSign();
    }

    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Результат деления числителя на знаменатель.</returns>
    public virtual double GetValue()
    {
        return (double)_numerator / _denominator;
    }

    /// <summary>
    /// Устанавливает числитель дроби. Знаменатель не изменяется.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public virtual void SetNumerator(int numerator)
    {
        _numerator = numerator;
    }

    /// <summary>
    /// Устанавливает знаменатель дроби. Отрицательный знаменатель
    /// переносит знак в числитель.
    /// </summary>
    /// <param name="denominator">Новый знаменатель; не может быть равен нулю.</param>
    /// <exception cref="ArgumentException">Знаменатель равен нулю.</exception>
    public virtual void SetDenominator(int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));
        }

        _denominator = denominator;
        NormalizeSign();
    }

    /// <summary>
    /// Возвращает строковое представление дроби.
    /// </summary>
    /// <returns>Строка вида «числитель/знаменатель».</returns>
    public override string ToString()
    {
        return $"{_numerator}/{_denominator}";
    }

    /// <summary>
    /// Создаёт копию дроби.
    /// </summary>
    /// <returns>Новая дробь с теми же числителем и знаменателем.</returns>
    public Fraction Clone()
    {
        return new Fraction(_numerator, _denominator);
    }

    /// <summary>
    /// Создаёт копию дроби через интерфейс <see cref="ICloneable"/>.
    /// </summary>
    /// <returns>Новая дробь с теми же числителем и знаменателем.</returns>
    object ICloneable.Clone()
    {
        return Clone();
    }

    /// <summary>
    /// Сравнивает дроби по состоянию: числителю и знаменателю.
    /// </summary>
    /// <param name="other">Другая дробь.</param>
    /// <returns><c>true</c>, если числители и знаменатели совпадают.</returns>
    public bool Equals(Fraction? other)
    {
        return other is not null
            && _numerator == other._numerator
            && _denominator == other._denominator;
    }

    /// <summary>
    /// Сравнивает дробь с произвольным объектом по состоянию.
    /// </summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns><c>true</c>, если объект является дробью с теми же полями.</returns>
    public override bool Equals(object? obj)
    {
        return Equals(obj as Fraction);
    }

    /// <summary>
    /// Возвращает хеш-код дроби на основе числителя и знаменателя.
    /// </summary>
    /// <returns>Хеш-код состояния дроби.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(_numerator, _denominator);
    }

    /// <summary>
    /// Проверяет равенство двух дробей по состоянию.
    /// </summary>
    /// <param name="left">Левая дробь.</param>
    /// <param name="right">Правая дробь.</param>
    /// <returns><c>true</c>, если дроби равны или обе равны <c>null</c>.</returns>
    public static bool operator ==(Fraction? left, Fraction? right)
    {
        return object.Equals(left, right);
    }

    /// <summary>
    /// Проверяет неравенство двух дробей по состоянию.
    /// </summary>
    /// <param name="left">Левая дробь.</param>
    /// <param name="right">Правая дробь.</param>
    /// <returns><c>true</c>, если дроби не равны.</returns>
    public static bool operator !=(Fraction? left, Fraction? right)
    {
        return !object.Equals(left, right);
    }

    /// <summary>
    /// Складывает две дроби.
    /// </summary>
    /// <param name="left">Первая дробь.</param>
    /// <param name="right">Вторая дробь.</param>
    /// <returns>Новая дробь — сумма.</returns>
    /// <exception cref="ArgumentNullException">Одна из дробей равна <c>null</c>.</exception>
    public static Fraction operator +(Fraction left, Fraction right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        checked
        {
            long numerator = (long)left._numerator * right._denominator
                + (long)right._numerator * left._denominator;
            long denominator = (long)left._denominator * right._denominator;

            return FromLong(numerator, denominator);
        }
    }

    /// <summary>
    /// Вычитает одну дробь из другой.
    /// </summary>
    /// <param name="left">Уменьшаемое.</param>
    /// <param name="right">Вычитаемое.</param>
    /// <returns>Новая дробь — разность.</returns>
    /// <exception cref="ArgumentNullException">Одна из дробей равна <c>null</c>.</exception>
    public static Fraction operator -(Fraction left, Fraction right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        checked
        {
            long numerator = (long)left._numerator * right._denominator
                - (long)right._numerator * left._denominator;
            long denominator = (long)left._denominator * right._denominator;

            return FromLong(numerator, denominator);
        }
    }

    /// <summary>
    /// Умножает две дроби.
    /// </summary>
    /// <param name="left">Первый множитель.</param>
    /// <param name="right">Второй множитель.</param>
    /// <returns>Новая дробь — произведение.</returns>
    /// <exception cref="ArgumentNullException">Одна из дробей равна <c>null</c>.</exception>
    public static Fraction operator *(Fraction left, Fraction right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        checked
        {
            long numerator = (long)left._numerator * right._numerator;
            long denominator = (long)left._denominator * right._denominator;

            return FromLong(numerator, denominator);
        }
    }

    /// <summary>
    /// Делит одну дробь на другую.
    /// </summary>
    /// <param name="left">Делимое.</param>
    /// <param name="right">Делитель.</param>
    /// <returns>Новая дробь — частное.</returns>
    /// <exception cref="ArgumentNullException">Одна из дробей равна <c>null</c>.</exception>
    /// <exception cref="DivideByZeroException">Числитель делителя равен нулю.</exception>
    public static Fraction operator /(Fraction left, Fraction right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        if (right._numerator == 0)
        {
            throw new DivideByZeroException("Нельзя делить на дробь с нулевым числителем.");
        }

        checked
        {
            long numerator = (long)left._numerator * right._denominator;
            long denominator = (long)left._denominator * right._numerator;

            return FromLong(numerator, denominator);
        }
    }

    /// <summary>
    /// Складывает дробь с целым числом.
    /// </summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь — сумма.</returns>
    public static Fraction operator +(Fraction left, int right)
    {
        return left + new Fraction(right, 1);
    }

    /// <summary>
    /// Складывает целое число с дробью.
    /// </summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь.</param>
    /// <returns>Новая дробь — сумма.</returns>
    public static Fraction operator +(int left, Fraction right)
    {
        return new Fraction(left, 1) + right;
    }

    /// <summary>
    /// Вычитает целое число из дроби.
    /// </summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь — разность.</returns>
    public static Fraction operator -(Fraction left, int right)
    {
        return left - new Fraction(right, 1);
    }

    /// <summary>
    /// Вычитает дробь из целого числа.
    /// </summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь.</param>
    /// <returns>Новая дробь — разность.</returns>
    public static Fraction operator -(int left, Fraction right)
    {
        return new Fraction(left, 1) - right;
    }

    /// <summary>
    /// Умножает дробь на целое число.
    /// </summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь — произведение.</returns>
    public static Fraction operator *(Fraction left, int right)
    {
        return left * new Fraction(right, 1);
    }

    /// <summary>
    /// Умножает целое число на дробь.
    /// </summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь.</param>
    /// <returns>Новая дробь — произведение.</returns>
    public static Fraction operator *(int left, Fraction right)
    {
        return new Fraction(left, 1) * right;
    }

    /// <summary>
    /// Делит дробь на целое число.
    /// </summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь — частное.</returns>
    /// <exception cref="DivideByZeroException">Целое число равно нулю.</exception>
    public static Fraction operator /(Fraction left, int right)
    {
        return left / new Fraction(right, 1);
    }

    /// <summary>
    /// Делит целое число на дробь.
    /// </summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь.</param>
    /// <returns>Новая дробь — частное.</returns>
    public static Fraction operator /(int left, Fraction right)
    {
        return new Fraction(left, 1) / right;
    }

    /// <summary>
    /// Переносит знак отрицательного знаменателя в числитель,
    /// чтобы знаменатель всегда был положительным.
    /// </summary>
    private void NormalizeSign()
    {
        if (_denominator < 0)
        {
            long numerator = -(long)_numerator;
            long denominator = -(long)_denominator;

            _numerator = checked((int)numerator);
            _denominator = checked((int)denominator);
        }
    }

    /// <summary>
    /// Создаёт дробь из длинных числителя и знаменателя с предварительным сокращением.
    /// </summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель.</param>
    /// <returns>Новая сокращённая дробь.</returns>
    /// <exception cref="OverflowException">Значение не помещается в тип <c>int</c>.</exception>
    private static Fraction FromLong(long numerator, long denominator)
    {
        long gcd = Gcd(Math.Abs(numerator), Math.Abs(denominator));

        numerator /= gcd;
        denominator /= gcd;

        return new Fraction(checked((int)numerator), checked((int)denominator));
    }

    /// <summary>
    /// Вычисляет наибольший общий делитель двух чисел.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <returns>НОД чисел; если оба числа равны нулю, возвращает 1.</returns>
    private static long Gcd(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            long remainder = a % b;
            a = b;
            b = remainder;
        }

        return a == 0 ? 1 : a;
    }
}
