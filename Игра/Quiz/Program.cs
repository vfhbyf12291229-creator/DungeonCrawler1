using System;

namespace Quiz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] questions = {
                "Какой язык программирования мы изучаем?",
                "Сколько бит в одном байте?",
                "С какого индекса начинается массив в C#?",
                "Как называется главный метод программы в C#?",
                "Что выведет Console.WriteLine(2 + 2)?"
            };

            string[,] options = {
                { "1) Python", "2) C#", "3) Java", "4) C++" },
                { "1) 4", "2) 8", "3) 16", "4) 32" },
                { "1) 1", "2) 2", "3) 0", "4) -1" },
                { "1) Start", "2) Begin", "3) Main", "4) Run" },
                { "1) 4", "2) 22", "3) Ошибку", "4) 44" }
            };

            int[] correct = { 2, 2, 3, 3, 1 };
            int score = 0;

            for (int i = 0; i < questions.Length; i++)
            {
                if (!Console.IsOutputRedirected)
                    Console.Clear();
                if (i == 0)
                {
                    Console.WriteLine("Привет! Это викторина по C#.");
                    Console.WriteLine("Выбери один ответ от 1 до 4. За верный ответ получишь 1 балл.");
                }

                Console.WriteLine("Вопрос " + (i + 1) + ". " + questions[i]);
                for (int j = 0; j < options.GetLength(1); j++)
                    Console.WriteLine(options[i, j]);

                string answer;
                bool valid;
                do
                {
                    Console.Write("Твой ответ: ");
                    answer = Console.ReadLine();
                    if (answer == null)
                        return;

                    valid = answer == "1" || answer == "2" || answer == "3" || answer == "4";
                    if (!valid)
                        Console.WriteLine("Введи цифру от 1 до 4");
                }
                while (!valid);

                if (answer == correct[i].ToString())
                {
                    score++;
                    Console.WriteLine("Верно!");
                }
                else
                    Console.WriteLine("Неверно. Правильный ответ: " + options[i, correct[i] - 1]);

                if (i < questions.Length - 1)
                {
                    Console.WriteLine("Нажми Enter для следующего вопроса");
                    Console.ReadLine();
                }
            }

            int percent = score * 100 / questions.Length;
            Console.WriteLine("Верных ответов: " + score + " из " + questions.Length + " (" + percent + "%)");

            if (percent < 40)
                Console.WriteLine("Титул: Новичок");
            else if (percent < 70)
                Console.WriteLine("Титул: Знаток");
            else if (percent < 90)
                Console.WriteLine("Титул: Мастер");
            else
                Console.WriteLine("Титул: Гений");
        }
    }
}
