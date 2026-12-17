using System;

namespace Lab_06
{
    /// <summary>
    /// Собака, которая тоже умеет мяукать (для проверки интерфейса IMeowable).
    /// </summary>
    internal class Dog : IMeowable
    {
        private string _name;

        /// <summary>
        /// Создаёт собаку с указанным именем.
        /// </summary>
        /// <param name="name">Имя собаки. Не может быть пустым.</param>
        /// <exception cref="ArgumentException">Если имя пустое или null.</exception>
        public Dog(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя не может быть пустым.", nameof(name));
            }

            _name = name;
        }

        /// <summary>
        /// Имя собаки.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Имя не может быть пустым.", nameof(value));
                }

                _name = value;
            }
        }

        /// <summary>
        /// Собака мяукает.
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{_name}: мяу? (вообще-то я собака)");
        }
    }
}