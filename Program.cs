using System;
using System.Collections.Generic;
using pract;

namespace Lab_06
{
    /// <summary>
    /// Делегат для арифметической операции над двумя целыми числами.
    /// </summary>
    public delegate int MathOperation(int a, int b);

    /// <summary>
    /// Точка входа в программу. Содержит пользовательское меню для демонстрации всех заданий.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Запускает меню и обрабатывает выбор пользователя.
        /// </summary>
        static void Main(string[] args)
        {
            var checker = new Checker();
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine(" Лабораторная №6 ");
                Console.WriteLine("1. Задание 1. Калькулятор (делегаты)");
                Console.WriteLine("2. Задание 2. Расширяющие методы");
                Console.WriteLine("3. Задание 3. Анонимные типы");
                Console.WriteLine("4. Задание 4. Кот (интерфейсы + Proxy)");
                Console.WriteLine("5. Задание 5. Дроби");
                Console.WriteLine("0. Выход");
                Console.WriteLine();

                int choice = checker.ReadInt("Выберите задание:", 0, 5);

                switch (choice)
                {
                    case 1:
                        MenuTask1(checker);
                        break;
                    case 2:
                        MenuTask2(checker);
                        break;
                    case 3:
                        MenuTask3(checker);
                        break;
                    case 4:
                        MenuTask4(checker);
                        break;
                    case 5:
                        MenuTask5(checker);
                        break;
                    case 0:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
        }


        /// <summary>
        /// Подменю задания 1.
        /// </summary>
        static void MenuTask1(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 1. Калькулятор ");
            Console.WriteLine("1. Базовая задача: делегаты для сложения, вычитания, умножения");
            Console.WriteLine("2. Делегат как параметр (Calculate)");
            Console.WriteLine("0. Назад");
            Console.WriteLine();

            int choice = checker.ReadInt("Выберите подзадачу:", 0, 2);

            switch (choice)
            {
                case 1:
                    Task1_1(checker);
                    break;
                case 2:
                    Task1_2(checker);
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }

        /// <summary>
        /// Задание 1.1: базовый делегат.
        /// </summary>
        static void Task1_1(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 1.1. Базовый делегат ");

            var calc = new Calculator();

            MathOperation opAdd = calc.Add;
            MathOperation opSub = calc.Subtract;
            MathOperation opMul = calc.Multiply;

            int a = checker.ReadInt("Введите первое число:");
            int b = checker.ReadInt("Введите второе число:");

            Console.WriteLine($"  Сложение {a} и {b} = {opAdd(a, b)}");
            Console.WriteLine($"  Вычитание {a} и {b} = {opSub(a, b)}");
            Console.WriteLine($"  Умножение {a} и {b} = {opMul(a, b)}");
        }

        /// <summary>
        /// Задание 1.2: делегат как параметр.
        /// </summary>
        static void Task1_2(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 1.2. Делегат как параметр ");

            var calc = new Calculator();

            int a = checker.ReadInt("Введите первое число:");
            int b = checker.ReadInt("Введите второе число:");

            Console.WriteLine($"  Сложение {a} и {b} = {calc.Calculate(a, b, calc.Add)}");
            Console.WriteLine($"  Вычитание {a} и {b} = {calc.Calculate(a, b, calc.Subtract)}");
            Console.WriteLine($"  Умножение {a} и {b} = {calc.Calculate(a, b, calc.Multiply)}");
        }


        /// <summary>
        /// Подменю задания 2.
        /// </summary>
        static void MenuTask2(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 2. Расширяющие методы ");
            Console.WriteLine("1. Проверка строки на палиндром");
            Console.WriteLine("2. Сумма чётных чисел списка");
            Console.WriteLine("0. Назад");
            Console.WriteLine();

            int choice = checker.ReadInt("Выберите подзадачу:", 0, 2);

            switch (choice)
            {
                case 1:
                    Task2_1(checker);
                    break;
                case 2:
                    Task2_2(checker);
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }

        /// <summary>
        /// Задание 2.1: расширяющий метод для строки.
        /// </summary>
        static void Task2_1(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 2.1. Проверка на палиндром ");

            string text = checker.ReadString("Введите строку:");
            Console.WriteLine($"  Строка \"{text}\" — палиндром: {text.IsPalindrome()}");
        }

        /// <summary>
        /// Задание 2.2: расширяющий метод для коллекции.
        /// </summary>
        static void Task2_2(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 2.2. Сумма чётных чисел ");

            var list = new List<int>();
            int count = checker.ReadInt("Сколько чисел в списке?", 1, 100);
            for (int i = 0; i < count; i++)
            {
                list.Add(checker.ReadInt($"Введите число #{i + 1}:"));
            }

            Console.WriteLine($"  Сумма чётных чисел в списке = {list.SumEven()}");
        }


        /// <summary>
        /// Подменю задания 3.
        /// </summary>
        static void MenuTask3(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 3. Анонимные типы ");
            Console.WriteLine("1. Анонимный тип из объекта Book");
            Console.WriteLine("2. Массив анонимных типов (координаты)");
            Console.WriteLine("0. Назад");
            Console.WriteLine();

            int choice = checker.ReadInt("Выберите подзадачу:", 0, 2);

            switch (choice)
            {
                case 1:
                    Task3_1(checker);
                    break;
                case 2:
                    Task3_2();
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }

        /// <summary>
        /// Задание 3.1: анонимный тип из объекта.
        /// </summary>
        static void Task3_1(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 3.1. Анонимный тип из объекта Book ");

            var bookDemo = new BookDemo();
            bookDemo.Run(checker);
        }

        /// <summary>
        /// Задание 3.2: массив анонимных типов.
        /// </summary>
        static void Task3_2()
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 3.2. Массив анонимных типов ");

            var pointPrinter = new PointPrinter();
            pointPrinter.Run();
        }


        /// <summary>
        /// Подменю задания 4.
        /// </summary>
        static void MenuTask4(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 4. Кот ");
            Console.WriteLine("1. Кот мяукает");
            Console.WriteLine("2. Интерфейс IMeowable и MeowsCare");
            Console.WriteLine("3. Proxy — подсчёт мяуканий");
            Console.WriteLine("0. Назад");
            Console.WriteLine();

            int choice = checker.ReadInt("Выберите подзадачу:", 0, 3);

            switch (choice)
            {
                case 1:
                    Task4_1(checker);
                    break;
                case 2:
                    Task4_2(checker);
                    break;
                case 3:
                    Task4_3(checker);
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }

        /// <summary>
        /// Задание 4.1: кот мяукает.
        /// </summary>
        static void Task4_1(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 4.1. Кот мяукает ");

            string catName = checker.ReadName("Введите имя кота:");
            var cat = new Cat(catName);
            Console.WriteLine($"  Текстовая форма: {cat}");
            Console.WriteLine("  Мяукает один раз:");
            cat.Meow();
            Console.WriteLine("  Мяукает три раза:");
            cat.Meow(3);
        }

        /// <summary>
        /// Задание 4.2: интерфейс IMeowable и метод MeowsCare.
        /// </summary>
        static void Task4_2(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 4.2. Интерфейс IMeowable и MeowsCare ");

            var meowables = new List<IMeowable>();

            int catCount = checker.ReadInt("Сколько котов добавить?", 1, 10);
            for (int i = 0; i < catCount; i++)
            {
                string name = checker.ReadName($"Имя кота #{i + 1}:");
                meowables.Add(new Cat(name));
            }

            string dogName = checker.ReadName("Введите имя собаки (для проверки интерфейса):");
            meowables.Add(new Dog(dogName));

            Console.WriteLine("  Вызываем мяуканье у всех объектов:");
            MeowHelper.MeowsCare(meowables);
        }

        /// <summary>
        /// Задание 4.3: Proxy для подсчёта мяуканий.
        /// </summary>
        static void Task4_3(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 4.3. Proxy — подсчёт мяуканий ");

            string catName = checker.ReadName("Введите имя кота:");
            var proxy = new CatCounterProxy(new Cat(catName));
            int times = checker.ReadInt("Сколько раз передать кота?", 1, 100);

            var proxyList = new List<IMeowable>();
            for (int i = 0; i < times; i++)
            {
                proxyList.Add(proxy);
            }

            MeowHelper.MeowsCare(proxyList);
            Console.WriteLine($"  Кот мяукал {proxy.MeowCount} раз");
        }


        /// <summary>
        /// Подменю задания 5.
        /// </summary>
        static void MenuTask5(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 5. Дроби ");
            Console.WriteLine("1. Дроби: создание и арифметические операции");
            Console.WriteLine("2. Сравнение дробей");
            Console.WriteLine("3. Клонирование дроби");
            Console.WriteLine("4. Кэширующая дробь");
            Console.WriteLine("0. Назад");
            Console.WriteLine();

            int choice = checker.ReadInt("Выберите подзадачу:", 0, 4);

            switch (choice)
            {
                case 1:
                    Task5_1(checker);
                    break;
                case 2:
                    Task5_2(checker);
                    break;
                case 3:
                    Task5_3(checker);
                    break;
                case 4:
                    Task5_4(checker);
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }

        /// <summary>
        /// Задание 5.1: создание дробей и арифметические операции.
        /// </summary>
        static void Task5_1(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 5.1. Дроби и операции ");

            var f1 = ReadFraction(checker, "f1");
            var f2 = ReadFraction(checker, "f2");
            var f3 = ReadFraction(checker, "f3");

            Console.WriteLine($"  f1 = {f1}");
            Console.WriteLine($"  f2 = {f2}");
            Console.WriteLine($"  f3 = {f3}");

            Console.WriteLine();
            Console.WriteLine("  Операции над дробями:");
            Console.WriteLine($"    {f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"    {f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"    {f1} * {f2} = {f1 * f2}");
            Console.WriteLine($"    {f1} / {f2} = {f1 / f2}");

            int k = checker.ReadInt("  Целое число для операций с f1:");
            Console.WriteLine($"    {f1} + {k} = {f1 + k}");
            Console.WriteLine($"    {f1} - {k} = {f1 - k}");
            Console.WriteLine($"    {f1} * {k} = {f1 * k}");
            Console.WriteLine($"    {f1} / {k} = {f1 / k}");

            Console.WriteLine($"  ({f1} + {f2}) / {f3} - 5 = {(f1 + f2) / f3 - 5}");
        }

        /// <summary>
        /// Задание 5.2: сравнение дробей.
        /// </summary>
        static void Task5_2(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 5.2. Сравнение дробей ");

            var f1 = ReadFraction(checker, "f1");
            var f2 = ReadFraction(checker, "f2");

            Console.WriteLine($"  {f1} и {f2} равны: {f1.Equals(f2)}");
        }

        /// <summary>
        /// Задание 5.3: клонирование дроби.
        /// </summary>
        static void Task5_3(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 5.3. Клонирование дроби ");

            var f1 = ReadFraction(checker, "f1");
            var clone = (Fraction)f1.Clone();

            Console.WriteLine($"  Оригинал: {f1}");
            Console.WriteLine($"  Клон: {clone}");
            Console.WriteLine($"  Клон и оригинал равны: {clone.Equals(f1)}");
        }

        /// <summary>
        /// Задание 5.4: кэширующая дробь.
        /// </summary>
        static void Task5_4(Checker checker)
        {
            Console.WriteLine();
            Console.WriteLine(" Задание 5.4. Кэширующая дробь ");

            int nom = checker.ReadInt("Числитель:");
            int den = checker.ReadInt("Знаменатель (не 0):");
            while (den == 0)
            {
                Console.WriteLine("Знаменатель не может быть нулём!");
                den = checker.ReadInt("Введите знаменатель ещё раз:");
            }

            var cached = new CachedFraction(nom, den);
            Console.WriteLine($"  Вещественное значение {nom}/{den} = {cached.GetValue()}");

            int newNom = checker.ReadInt("Новый числитель:");
            cached.SetNumerator(newNom);
            Console.WriteLine($"  Вещественное значение после изменения = {cached.GetValue()}");
        }

        /// <summary>
        /// Считывает дробь с клавиатуры, проверяя, что знаменатель не равен нулю.
        /// </summary>
        /// <param name="checker">Объект для безопасного ввода.</param>
        /// <param name="name">Имя дроби для подсказки.</param>
        static Fraction ReadFraction(Checker checker, string name)
        {
            int nom = checker.ReadInt($"Числитель {name}:");
            int den = checker.ReadInt($"Знаменатель {name} (не 0):");
            while (den == 0)
            {
                Console.WriteLine("Знаменатель не может быть нулём!");
                den = checker.ReadInt($"Введите знаменатель {name} ещё раз:");
            }
            return new Fraction(nom, den);
        }
    }
}