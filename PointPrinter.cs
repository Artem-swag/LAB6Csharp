using System;

namespace Lab_06
{
    /// <summary>
    /// Демонстрация задания 3.2: массив анонимных типов с координатами.
    /// </summary>
    internal class PointPrinter
    {
        private readonly Random _random = new Random();

        /// <summary>
        /// Создаёт массив из пяти анонимных координат и выводит их.
        /// </summary>
        public void Run()
        {
            var points = new[]
            {
                new { X = _random.Next(1, 100), Y = _random.Next(1, 100) },
                new { X = _random.Next(1, 100), Y = _random.Next(1, 100) },
                new { X = _random.Next(1, 100), Y = _random.Next(1, 100) },
                new { X = _random.Next(1, 100), Y = _random.Next(1, 100) },
                new { X = _random.Next(1, 100), Y = _random.Next(1, 100) },
            };

            for (int i = 0; i < points.Length; i++)
            {
                Console.WriteLine($"Точка {i + 1}: X = {points[i].X}, Y = {points[i].Y}");
            }
        }
    }
}
