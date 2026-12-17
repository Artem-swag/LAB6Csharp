using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_06
{
    /// <summary>
    /// Сущность «Дробь».
    /// </summary>
    internal class Fraction : ICloneable, IFractionValue
    {
        private int _nom;
        private int _den;

        /// <summary>
        /// Создаёт дробь 0/1.
        /// </summary>
        public Fraction()
        {
            _nom = 0;
            _den = 1;
        }

        /// <summary>
        /// Создаёт дробь с указанным числителем и знаменателем.
        /// </summary>
        /// <param name="nom">Числитель.</param>
        /// <param name="den">Знаменатель. Не может быть нулём.</param>
        /// <exception cref="DivideByZeroException">Если знаменатель равен нулю.</exception>
        public Fraction(int nom, int den)
        {
            _nom = nom;
            Den = den;
        }

        /// <summary>
        /// Числитель дроби.
        /// </summary>
        public int Nom
        {
            get { return _nom; }
            set { _nom = value; }
        }

        /// <summary>
        /// Знаменатель дроби. Не может быть нулём; отрицательное значение нормализуется.
        /// </summary>
        /// <exception cref="DivideByZeroException">Если значение равно нулю.</exception>
        public int Den
        {
            get { return _den; }
            set
            {
                if (value == 0)
                    throw new DivideByZeroException("Знаменатель не может быть нулём.");

                if (value < 0)
                {
                    _nom = -_nom;
                    value = -value;
                }

                _den = value;
            }
        }

        /// <summary>
        /// Складывает две дроби.
        /// </summary>
        public Fraction Add(Fraction other)
        {
            int newNom = _nom * other._den + other._nom * _den;
            int newDen = _den * other._den;
            return new Fraction(newNom, newDen);
        }

        /// <summary>
        /// Складывает дробь с целым числом.
        /// </summary>
        public Fraction Add(int number)
        {
            var other = new Fraction(number, 1);
            return Add(other);
        }

        /// <summary>
        /// Вычитает одну дробь из другой.
        /// </summary>
        public Fraction Sub(Fraction other)
        {
            int newNom = _nom * other._den - other._nom * _den;
            int newDen = _den * other._den;
            return new Fraction(newNom, newDen);
        }

        /// <summary>
        /// Вычитает целое число из дроби.
        /// </summary>
        public Fraction Sub(int number)
        {
            var other = new Fraction(number, 1);
            return Sub(other);
        }

        /// <summary>
        /// Умножает две дроби.
        /// </summary>
        public Fraction Mul(Fraction other)
        {
            int newNom = _nom * other._nom;
            int newDen = _den * other._den;
            return new Fraction(newNom, newDen);
        }

        /// <summary>
        /// Умножает дробь на целое число.
        /// </summary>
        public Fraction Mul(int number)
        {
            var other = new Fraction(number, 1);
            return Mul(other);
        }

        /// <summary>
        /// Делит одну дробь на другую.
        /// </summary>
        /// <exception cref="DivideByZeroException">Если делитель равен нулю.</exception>
        public Fraction Div(Fraction other)
        {
            if (other._nom == 0)
                throw new DivideByZeroException("Деление на ноль.");

            int newNom = _nom * other._den;
            int newDen = _den * other._nom;
            return new Fraction(newNom, newDen);
        }

        /// <summary>
        /// Делит дробь на целое число.
        /// </summary>
        /// <exception cref="DivideByZeroException">Если делитель равен нулю.</exception>
        public Fraction Div(int number)
        {
            if (number == 0)
                throw new DivideByZeroException("Деление на ноль.");

            var other = new Fraction(number, 1);
            return Div(other);
        }

        /// <summary>
        /// Возвращает строковое представление дроби вида «числитель/знаменатель».
        /// </summary>
        public override string ToString()
        {
            return $"{_nom}/{_den}";
        }

        /// <summary>
        /// Сравнивает дроби по состоянию: равны, если совпадают числитель и знаменатель.
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj is Fraction other)
                return _nom == other._nom && _den == other._den;

            return false;
        }

        /// <summary>
        /// Возвращает хеш-код дроби.
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(_nom, _den);
        }

        /// <summary>
        /// Создаёт копию дроби.
        /// </summary>
        public object Clone()
        {
            return new Fraction(_nom, _den);
        }

        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        public double GetValue()
        {
            return (double)_nom / _den;
        }

        /// <summary>
        /// Устанавливает числитель дроби.
        /// </summary>
        /// <param name="nom">Новый числитель.</param>
        public void SetNumerator(int nom)
        {
            _nom = nom;
        }

        /// <summary>
        /// Устанавливает знаменатель дроби.
        /// </summary>
        /// <param name="den">Новый знаменатель. Не может быть нулём.</param>
        /// <exception cref="DivideByZeroException">Если знаменатель равен нулю.</exception>
        public void SetDenominator(int den)
        {
            Den = den;
        }

        /// <summary>
        /// Складывает две дроби.
        /// </summary>
        public static Fraction operator +(Fraction a, Fraction b) => a.Add(b);

        /// <summary>
        /// Складывает дробь с целым числом.
        /// </summary>
        public static Fraction operator +(Fraction a, int b) => a.Add(b);

        /// <summary>
        /// Складывает целое число с дробью.
        /// </summary>
        public static Fraction operator +(int a, Fraction b) => b.Add(a);

        /// <summary>
        /// Вычитает одну дробь из другой.
        /// </summary>
        public static Fraction operator -(Fraction a, Fraction b) => a.Sub(b);

        /// <summary>
        /// Вычитает целое число из дроби.
        /// </summary>
        public static Fraction operator -(Fraction a, int b) => a.Sub(b);

        /// <summary>
        /// Вычитает дробь из целого числа.
        /// </summary>
        public static Fraction operator -(int a, Fraction b) => new Fraction(a, 1).Sub(b);

        /// <summary>
        /// Умножает две дроби.
        /// </summary>
        public static Fraction operator *(Fraction a, Fraction b) => a.Mul(b);

        /// <summary>
        /// Умножает дробь на целое число.
        /// </summary>
        public static Fraction operator *(Fraction a, int b) => a.Mul(b);

        /// <summary>
        /// Умножает целое число на дробь.
        /// </summary>
        public static Fraction operator *(int a, Fraction b) => b.Mul(a);

        /// <summary>
        /// Делит одну дробь на другую.
        /// </summary>
        /// <exception cref="DivideByZeroException">Если делитель равен нулю.</exception>
        public static Fraction operator /(Fraction a, Fraction b) => a.Div(b);

        /// <summary>
        /// Делит дробь на целое число.
        /// </summary>
        /// <exception cref="DivideByZeroException">Если делитель равен нулю.</exception>
        public static Fraction operator /(Fraction a, int b) => a.Div(b);

        /// <summary>
        /// Делит целое число на дробь.
        /// </summary>
        /// <exception cref="DivideByZeroException">Если делитель равен нулю.</exception>
        public static Fraction operator /(int a, Fraction b) => new Fraction(a, 1).Div(b);
    }
}
