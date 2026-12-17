using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_06
{
    /// <summary>
    /// Интерфейс для получения вещественного значения дроби и изменения её числителя и знаменателя.
    /// </summary>
    internal interface IFractionValue
    {
        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        double GetValue();

        /// <summary>
        /// Устанавливает числитель дроби.
        /// </summary>
        /// <param name="numerator">Новый числитель.</param>
        void SetNumerator(int numerator);

        /// <summary>
        /// Устанавливает знаменатель дроби.
        /// </summary>
        /// <param name="denominator">Новый знаменатель. Не может быть нулём.</param>
        void SetDenominator(int denominator);
    }
}
