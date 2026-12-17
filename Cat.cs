using System;

namespace Lab_06
{
    /// <summary>
    /// Сущность «Кот».
    /// </summary>
    internal class Cat : IMeowable
    {
        private string _name;

        /// <summary>
        /// Создаёт кота с указанным именем.
        /// </summary>
        /// <param name="name">Имя кота. Не может быть пустым.</param>
        /// <exception cref="ArgumentException">Если имя пустое или null.</exception>
        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя кота не может быть пустым.", nameof(name));
            }

            _name = name;
        }

        /// <summary>
        /// Имя кота.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Имя кота не может быть пустым.", nameof(value));
                }

                _name = value;
            }
        }

        /// <summary>
        /// Приводит кота к текстовой форме вида «кот: Имя».
        /// </summary>
        public override string ToString()
        {
            return $"кот: {_name}";
        }

        /// <summary>
        /// Кот мяукает один раз: «Имя: мяу!».
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{_name}: мяу!");
        }

        /// <summary>
        /// Кот мяукает N раз: «Имя: мяу-мяу-...мяу!».
        /// </summary>
        /// <param name="times">Количество мяуканий (должно быть больше 0).</param>
        /// <exception cref="ArgumentOutOfRangeException">Если times &lt;= 0.</exception>
        public void Meow(int times)
        {
            if (times <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(times), "Количество мяуканий должно быть положительным.");
            }

            Console.Write($"{_name}: ");
            for (int i = 0; i < times; i++)
            {
                Console.Write("мяу");
                if (i < times - 1)
                {
                    Console.Write("-");
                }
            }
            Console.WriteLine("!");
        }
    }
}