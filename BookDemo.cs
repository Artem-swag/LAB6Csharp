using System;
using pract;

namespace Lab_06
{
    /// <summary>
    /// Демонстрация задания 3.1: анонимный тип из объекта Book.
    /// </summary>
    internal class BookDemo
    {
        /// <summary>
        /// Создаёт книгу, формирует анонимный объект только с Title и Author и выводит его свойства.
        /// </summary>
        /// <param name="checker">Объект для безопасного ввода с клавиатуры.</param>
        public void Run(Checker checker)
        {
            string title = checker.ReadString("Введите заголовок книги:");
            string author = checker.ReadName("Введите автора книги:");
            int year = checker.ReadInt("Введите год издания:");

            var book = new Book(title, author, year);

            var bookShort = new { book.Title, book.Author };

            Console.WriteLine($"Title: {bookShort.Title}");
            Console.WriteLine($"Author: {bookShort.Author}");
        }
    }
}
