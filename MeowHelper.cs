using System;
using System.Collections.Generic;

namespace Lab_06
{
    /// <summary>
    /// Вспомогательные методы для работы с мяукающими объектами.
    /// </summary>
    internal static class MeowHelper
    {
        /// <summary>
        /// Вызывает мяуканье у каждого объекта в коллекции.
        /// </summary>
        /// <param name="meowables">Коллекция мяукающих объектов.</param>
        /// <exception cref="ArgumentNullException">Если коллекция null.</exception>
        public static void MeowsCare(IEnumerable<IMeowable> meowables)
        {
            if (meowables == null)
            {
                throw new ArgumentNullException(nameof(meowables), "Коллекция не может быть null.");
            }

            foreach (var m in meowables)
            {
                if (m != null)
                {
                    m.Meow();
                }
            }
        }
    }
}