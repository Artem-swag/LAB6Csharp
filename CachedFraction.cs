using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_06
{
    /// <summary>
    /// Дробь, кэширующая вычисление вещественного значения.
    /// </summary>
    internal class CachedFraction : IFractionValue
    {
        private int _nom;
        private int _den;
        private double? _cachedValue;

        /// <summary>
        /// Создаёт кэширующую дробь с указанным числителем и знаменателем.
        /// </summary>
        /// <param name="nom">Числитель.</param>
        /// <param name="den">Знаменатель. Не может быть нулём.</param>
        /// <exception cref="DivideByZeroException">Если знаменатель равен нулю.</exception>
        public CachedFraction(int nom, int den)
        {
            if (den == 0)
                throw new DivideByZeroException("Знаменатель не может быть нулём.");

            if (den < 0)
            {
                nom = -nom;
                den = -den;
            }

            _nom = nom;
            _den = den;
        }

        /// <summary>
        /// Возвращает вещественное значение дроби, вычисляя его при первом обращении и кэшируя.
        /// </summary>
        public double GetValue()
        {
            if (_cachedValue == null)
                _cachedValue = (double)_nom / _den;

            return _cachedValue.Value;
        }

        /// <summary>
        /// Устанавливает числитель и сбрасывает кэш.
        /// </summary>
        /// <param name="nom">Новый числитель.</param>
        public void SetNumerator(int nom)
        {
            _nom = nom;
            _cachedValue = null;
        }

        /// <summary>
        /// Устанавливает знаменатель и сбрасывает кэш.
        /// </summary>
        /// <param name="den">Новый знаменатель. Не может быть нулём.</param>
        /// <exception cref="DivideByZeroException">Если знаменатель равен нулю.</exception>
        public void SetDenominator(int den)
        {
            if (den == 0)
                throw new DivideByZeroException("Знаменатель не может быть нулём.");

            if (den < 0)
            {
                _nom = -_nom;
                den = -den;
            }

            _den = den;
            _cachedValue = null;
        }
    }
}
