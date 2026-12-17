using System;

namespace Lab_06
{
    /// <summary>
    /// Калькулятор с базовыми арифметическими операциями.
    /// </summary>
    internal class Calculator
    {
        /// <summary>
        /// Складывает два числа.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <returns>Сумма a и b.</returns>
        public int Add(int a, int b) => a + b;

        /// <summary>
        /// Вычитает одно число из другого.
        /// </summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Разность a и b.</returns>
        public int Subtract(int a, int b) => a - b;

        /// <summary>
        /// Умножает два числа.
        /// </summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Произведение a и b.</returns>
        public int Multiply(int a, int b) => a * b;

        /// <summary>
        /// Выполняет переданную операцию над двумя числами.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <param name="op">Делегат арифметической операции.</param>
        /// <returns>Результат операции op(a, b).</returns>
        /// <exception cref="ArgumentNullException">Если op == null.</exception>
        public int Calculate(int a, int b, MathOperation op)
        {
            if (op == null)
                throw new ArgumentNullException(nameof(op));

            return op(a, b);
        }
    }
}
