using System;

namespace Lab_06
{
    /// <summary>
    /// Заместитель (Proxy) для мяукающего объекта, подсчитывающий количество мяуканий.
    /// </summary>
    internal class CatCounterProxy : IMeowable
    {
        private readonly IMeowable _inner;
        private int _meowCount;

        /// <summary>
        /// Создаёт заместителя для указанного мяукающего объекта.
        /// </summary>
        /// <param name="inner">Настоящий объект, которому делегируются вызовы.</param>
        /// <exception cref="ArgumentNullException">Если inner == null.</exception>
        public CatCounterProxy(IMeowable inner)
        {
            if (inner == null)
            {
                throw new ArgumentNullException(nameof(inner), "Внутренний объект не может быть null.");
            }

            _inner = inner;
        }

        /// <summary>
        /// Количество мяуканий, выполненных через заместителя.
        /// </summary>
        public int MeowCount
        {
            get { return _meowCount; }
            private set { _meowCount = value; }
        }

        /// <summary>
        /// Делегирует мяуканье настоящему объекту и увеличивает счётчик.
        /// </summary>
        public void Meow()
        {
            _meowCount++;
            _inner.Meow();
        }
    }
}
