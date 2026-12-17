using System;

namespace Lab_06
{
    /// <summary>
    /// Расширяющие методы для типа string.
    /// </summary>
    internal static class StringExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом.
        /// </summary>
        /// <param name="s">Проверяемая строка.</param>
        /// <returns>true, если строка читается одинаково в обе стороны; иначе false.</returns>
        public static bool IsPalindrome(this string s)
        {
            if (s == null) return false;

            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                if (s[left] != s[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }
    }
}