using System;

namespace Lab_06
{
    /// <summary>
    /// Сущность «Книга».
    /// </summary>
    internal class Book
    {
        private string _title;
        private string _author;
        private int _year;

        /// <summary>
        /// Создаёт книгу со значениями по умолчанию.
        /// </summary>
        public Book()
        {
            _title = "Без заголовка";
            _author = "Безымянный";
            _year = 0;
        }

        /// <summary>
        /// Создаёт книгу с указанными заголовком, автором и годом.
        /// </summary>
        /// <param name="title">Заголовок книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания.</param>
        public Book(string title, string author, int year)
        {
            _title = title;
            _author = author;
            _year = year;
        }

        /// <summary>
        /// Заголовок книги.
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        /// <summary>
        /// Автор книги.
        /// </summary>
        public string Author
        {
            get { return _author; }
            set { _author = value; }
        }

        /// <summary>
        /// Год издания.
        /// </summary>
        public int Year
        {
            get { return _year; }
            set { _year = value; }
        }
    }
}