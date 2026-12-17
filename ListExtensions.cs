using System;
using System.Collections.Generic;

namespace Lab_06
{
    /// <summary>
    /// Расширяющие методы для коллекций.
    /// </summary>
    internal static class ListExtensions
    {
        /// <summary>
        /// Возвращает сумму только чётных чисел списка.
        /// </summary>
        /// <param name="list">Список целых чисел.</param>
        /// <returns>Сумма чётных чисел; 0, если список null или пуст.</returns>
        public static int SumEven(this List<int> list)
        {
            if (list == null) return 0;

            int summ = 0;

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] % 2 == 0)
                {
                    summ += list[i];
                }
            }

            return summ;
        }
    }
}
