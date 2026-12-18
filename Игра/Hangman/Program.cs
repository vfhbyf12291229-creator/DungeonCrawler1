using System;

namespace Hangman
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = { "ПРОГРАММА", "МАССИВ", "ЦИКЛ", "СТРОКА",
                               "КОМАНДА", "КНОПКА", "ИГРОК", "ЭКРАН" };

            string[] gallows = {
                " +---+\n |   |\n |\n |\n |\n=======",
                " +---+\n |   |\n |   О\n |\n |\n=======",
                " +---+\n |   |\n |   О\n |   |\n |\n=======",
                " +---+\n |   |\n |   О\n |  /|\n |\n=======",
                " +---+\n |   |\n |   О\n |  /|\\\n |\n=======",
                " +---+\n |   |\n |   О\n |  /|\\\n |  /\n=======",
                " +---+\n |   |\n |   О\n |  /|\\\n |  / \\\n======="
            };

            Random random = new Random();
            string word = words[random.Next(words.Length)];
            string used = "";
            int errors = 0;
            int left = word.Length;
            char[] answer = new char[word.Length];

            for (int i = 0; i < answer.Length; i++)
                answer[i] = '_';

            while (errors < 6 && left > 0)
            {
                Console.WriteLine(gallows[errors]);
                for (int i = 0; i < answer.Length; i++)
                    Console.Write(answer[i] + " ");

                Console.WriteLine();
                Console.WriteLine("Были буквы: " + used);
                Console.WriteLine("Осталось ошибок: " + (6 - errors));
                Console.Write("Введи букву: ");
                string letter = Console.ReadLine();
                if (letter == null)
                    return;

                letter = letter.ToUpper();
                if (letter.Length != 1 || !"АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ".Contains(letter))
                    Console.WriteLine("Введи одну русскую букву");
                else if (used.Contains(letter))
                    Console.WriteLine("Эта буква уже была");
                else
                {
                    used += letter + " ";
                    bool found = false;
                    for (int i = 0; i < word.Length; i++)
                    {
                        if (word[i] == letter[0])
                        {
                            answer[i] = letter[0];
                            left--;
                            found = true;
                        }
                    }

                    if (!found)
                        errors++;
                }
            }

            Console.WriteLine(gallows[errors]);
            if (left == 0)
                Console.WriteLine("Победа!");
            else
                Console.WriteLine("Проигрыш!");

            Console.WriteLine("Загаданное слово: " + word);
        }
    }
}
