/// <summary>
/// Делегат арифметической операции над двумя целыми числами.
/// </summary>
/// <param name="a">Первый операнд.</param>
/// <param name="b">Второй операнд.</param>
/// <returns>Результат операции.</returns>
public delegate int MathOperation(int a, int b);

/// <summary>
/// Набор арифметических операций и метод, принимающий делегат в качестве параметра.
/// </summary>
public static class Calculator
{
    /// <summary>
    /// Складывает два целых числа.
    /// </summary>
    /// <param name="a">Первое слагаемое.</param>
    /// <param name="b">Второе слагаемое.</param>
    /// <returns>Сумма чисел.</returns>
    public static int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// Вычитает второе число из первого.
    /// </summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Разность чисел.</returns>
    public static int Subtract(int a, int b)
    {
        return a - b;
    }

    /// <summary>
    /// Умножает два целых числа.
    /// </summary>
    /// <param name="a">Первый множитель.</param>
    /// <param name="b">Второй множитель.</param>
    /// <returns>Произведение чисел.</returns>
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    /// <summary>
    /// Выполняет арифметическую операцию, переданную в виде делегата.
    /// </summary>
    /// <param name="a">Первый операнд.</param>
    /// <param name="b">Второй операнд.</param>
    /// <param name="op">Делегат выполняемой операции.</param>
    /// <returns>Результат выполнения операции.</returns>
    /// <exception cref="ArgumentNullException">Делегат равен <c>null</c>.</exception>
    public static int Calculate(int a, int b, MathOperation op)
    {
        if (op is null)
        {
            throw new ArgumentNullException(nameof(op));
        }

        return op(a, b);
    }
}
