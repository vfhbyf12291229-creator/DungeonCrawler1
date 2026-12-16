using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dungeon01_Prototip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;

            // постоянные величины вынес в константы
            const int MaxHealth = 100;
            // строка состояния стоит под полем (поле 3 строки)
            const int StatusRow = 3;
            // строка где пишем вопросы игроку
            const int InputRow = 5;

            int playerHealth = MaxHealth, gold = 0, posX = 0, posY = 0, enemyDamage = 0;

            // игровое поле
            Console.BackgroundColor = ConsoleColor.Cyan;
            Console.WriteLine("#####");
            Console.WriteLine("#####");
            Console.WriteLine("#####");
            Console.ResetColor();

            // отрисовываем игрока
            Console.SetCursorPosition(posX, posY);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("H");
            Console.ResetColor();

            // строка состояния героя
            Console.SetCursorPosition(0, StatusRow);
            Console.WriteLine($"♡ {playerHealth}/{MaxHealth} ${gold,-5}");

            // получение урона
            Console.SetCursorPosition(0, InputRow);
            Console.Write("Введите урон противника: ");
            // если ввести слово то TryParse оставит 0 и программа не упадет
            int.TryParse(Console.ReadLine(), out enemyDamage);
            // здоровье после удара = здоровье - урон
            playerHealth -= enemyDamage;
            Console.SetCursorPosition(0, StatusRow);
            Console.WriteLine($"♡ {playerHealth}/{MaxHealth} ${gold,-5}");

            // перемещение игрока
            Console.SetCursorPosition(0, InputRow + 1);
            Console.Write("Введите направление движения: ");
            var key = Console.ReadKey();
            if (key.Key == ConsoleKey.D)
            {
                // стираем героя в старой клетке
                Console.SetCursorPosition(posX, posY);
                Console.BackgroundColor = ConsoleColor.Cyan;
                Console.Write("#");
                Console.ResetColor();
                posX += 1;
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("H");
                Console.ResetColor();
            }
            Console.SetCursorPosition(0, InputRow + 3);
            Console.ReadKey();
        }
    }
}
