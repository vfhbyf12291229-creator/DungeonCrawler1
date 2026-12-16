using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dungeon02_Usloviya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;

            // размер поля и остальные постоянные
            const int MapWidth = 10;
            const int MapHeight = 5;
            const int StatusRow = MapHeight + 1;
            const int MaxHealth = 100;
            const int HeroDamage = 25;
            const int PotionHeal = 30;
            // если здоровья меньше этого процента то пишем предупреждение
            const int DangerPercent = 30;

            int playerHealth = MaxHealth, gold = 0, posX = 0, posY = 0;
            int potions = 1, revives = 1, enemyDamage = 0;
            // по умолчанию лес, другие локации поменяют эти значения
            string monsterName = "Гоблин";
            int monsterHealth = 20, reward = 30;

            // сценарий 1 выбор локации
            Console.WriteLine("Вы в городе. Выберите локацию:");
            Console.WriteLine("1 - Лес (легко)");
            Console.WriteLine("2 - Поле (нормально)");
            Console.WriteLine("3 - Пещера с боссом (сложно)");
            string location = Console.ReadLine();
            // тут switch потому что одну переменную сравниваю с готовыми значениями
            switch (location)
            {
                case "1":
                    break;
                case "2":
                    monsterName = "Скелет";
                    monsterHealth = 50;
                    reward = 60;
                    break;
                case "3":
                    monsterName = "Босс";
                    monsterHealth = 120;
                    reward = 150;
                    break;
                default:
                    Console.WriteLine("Такой локации нет, идем в лес");
                    break;
            }

            // сценарий 2 задание у нпс
            Console.WriteLine($"NPC: убей монстра ({monsterName}), заплачу {reward} золота. Берешь? (да/нет)");
            string answer = Console.ReadLine();
            bool questTaken = false;
            if (answer == "да")
            {
                questTaken = true;
                Console.WriteLine("Задание принято");
            }
            else
            {
                Console.WriteLine("Ну как хочешь");
            }
            Console.WriteLine("Нажмите любую клавишу чтобы зайти на уровень");
            Console.ReadKey();
            Console.Clear();

            // игровое поле
            Console.WriteLine("##########");
            Console.WriteLine("##########");
            Console.WriteLine("##########");
            Console.WriteLine("##########");
            Console.WriteLine("##########");
            Console.SetCursorPosition(posX, posY);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("H");
            Console.ResetColor();

            Console.SetCursorPosition(0, StatusRow);
            Console.WriteLine($"♡ {playerHealth}/{MaxHealth} ${gold,-5} зелья: {potions}  {monsterName}: {monsterHealth}");
            Console.Write("WASD - идти, F - удар, H - зелье: ");

            // команда игрока
            var key = Console.ReadKey();
            Console.WriteLine();
            switch (key.Key)
            {
                case ConsoleKey.W:
                    // границы поля проверяю отдельным условием для каждой стороны
                    if (posY > 0)
                    {
                        posY -= 1;
                    }
                    else
                    {
                        Console.WriteLine("Там стена");
                    }
                    break;
                case ConsoleKey.S:
                    if (posY < MapHeight - 1)
                    {
                        posY += 1;
                    }
                    else
                    {
                        Console.WriteLine("Там стена");
                    }
                    break;
                case ConsoleKey.A:
                    if (posX > 0)
                    {
                        posX -= 1;
                    }
                    else
                    {
                        Console.WriteLine("Там стена");
                    }
                    break;
                case ConsoleKey.D:
                    if (posX < MapWidth - 1)
                    {
                        posX += 1;
                    }
                    else
                    {
                        Console.WriteLine("Там стена");
                    }
                    break;
                case ConsoleKey.F:
                    monsterHealth -= HeroDamage;
                    // здоровье монстра тоже не должно быть меньше нуля
                    if (monsterHealth < 0)
                    {
                        monsterHealth = 0;
                    }
                    Console.WriteLine($"Вы ударили, у монстра осталось {monsterHealth}");
                    break;
                case ConsoleKey.H:
                    // сценарий лечение
                    if (potions > 0)
                    {
                        potions -= 1;
                        playerHealth += PotionHeal;
                        // больше максимума нельзя
                        if (playerHealth > MaxHealth)
                        {
                            playerHealth = MaxHealth;
                        }
                        Console.WriteLine("Вы выпили зелье");
                    }
                    else
                    {
                        Console.WriteLine("Зелий нет");
                    }
                    break;
                default:
                    Console.WriteLine("Неизвестная команда, ход пропущен");
                    break;
            }

            // сценарий 3 получение урона, победа или поражение
            if (monsterHealth > 0)
            {
                Console.Write("Введите урон противника: ");
                int.TryParse(Console.ReadLine(), out enemyDamage);
                playerHealth -= enemyDamage;
            }

            // здоровье не уходит в минус
            if (playerHealth < 0)
            {
                playerHealth = 0;
            }

            // диапазоны здоровья поэтому if else if, сначала частные случаи
            if (playerHealth == 0 && revives > 0)
            {
                revives -= 1;
                playerHealth = MaxHealth / 2;
                Console.WriteLine("Вы погибли, но возродились!");
            }
            else if (playerHealth == 0)
            {
                Console.WriteLine("ПОРАЖЕНИЕ");
            }
            else if (playerHealth < MaxHealth * DangerPercent / 100)
            {
                Console.WriteLine("Внимание! Мало здоровья");
            }
            else
            {
                Console.WriteLine("Герой в порядке");
            }

            if (monsterHealth == 0 && playerHealth > 0)
            {
                Console.WriteLine("ПОБЕДА! Монстр убит");
                if (questTaken)
                {
                    gold += reward;
                    Console.WriteLine($"Задание выполнено, +{reward} золота");
                }
            }

            Console.WriteLine($"Итог: ♡ {playerHealth}/{MaxHealth} ${gold} зелья: {potions}");
            Console.ReadKey();
        }
    }
}
