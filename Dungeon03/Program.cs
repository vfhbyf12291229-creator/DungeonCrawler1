using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Dungeon03_Cikl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;

            const int MapWidth = 10;
            const int MapHeight = 6;
            const int StatusRow = MapHeight + 1;
            const int MaxHealth = 100;
            const int HeroDamage = 10;
            const int PotionHeal = 30;
            // выход из подземелья в правом нижнем углу
            const int ExitX = MapWidth - 1;
            const int ExitY = MapHeight - 1;
            // пауза одного шага цикла в миллисекундах
            const int TickTime = 100;
            // монстр бьет раз в 10 шагов цикла то есть примерно раз в секунду
            const int MonsterDelay = 10;

            int playerHealth = MaxHealth, gold = 0, posX = 0, posY = 0;
            int potions = 2, revives = 1;
            int monsterX = 6, monsterY = 2;
            // по умолчанию лес, другие локации поменяют значения
            string monsterName = "Гоблин";
            int monsterHealth = 40, monsterDamage = 10, reward = 30;

            Console.WriteLine("Вы в городе. Выберите локацию:");
            Console.WriteLine("1 - Лес (легко)");
            Console.WriteLine("2 - Поле (нормально)");
            Console.WriteLine("3 - Пещера с боссом (сложно)");
            string location = Console.ReadLine();
            switch (location)
            {
                case "1":
                    break;
                case "2":
                    monsterName = "Скелет";
                    monsterHealth = 60;
                    monsterDamage = 15;
                    reward = 60;
                    break;
                case "3":
                    monsterName = "Босс";
                    monsterHealth = 150;
                    monsterDamage = 30;
                    reward = 150;
                    break;
                default:
                    Console.WriteLine("Такой локации нет, идем в лес");
                    break;
            }

            Console.WriteLine($"NPC: убей монстра ({monsterName}), заплачу {reward} золота. Берешь? (да/нет)");
            string answer = Console.ReadLine();
            bool questTaken = false;
            if (answer == "да")
            {
                questTaken = true;
            }
            Console.Clear();

            // переменные от которых зависит цикл, в теле они меняются
            bool isWin = false;
            bool isDead = false;
            bool isExit = false;
            int tick = 0;
            bool nearMonster = false;
            string message = "Убей монстра и дойди до выхода E";

            // основной игровой цикл
            while (!isWin && !isDead && !isExit)
            {
                // читаю клавишу только если она нажата, чтобы монстр не ждал игрока
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    int newX = posX, newY = posY;
                    switch (key.Key)
                    {
                        case ConsoleKey.W:
                            newY -= 1;
                            break;
                        case ConsoleKey.S:
                            newY += 1;
                            break;
                        case ConsoleKey.A:
                            newX -= 1;
                            break;
                        case ConsoleKey.D:
                            newX += 1;
                            break;
                        case ConsoleKey.F:
                            if (nearMonster)
                            {
                                monsterHealth -= HeroDamage;
                                message = "Вы ударили монстра";
                                if (monsterHealth <= 0)
                                {
                                    monsterHealth = 0;
                                    message = "Монстр убит, идите к выходу";
                                }
                            }
                            else
                            {
                                message = "Рядом никого нет";
                            }
                            break;
                        case ConsoleKey.H:
                            if (potions > 0)
                            {
                                potions -= 1;
                                playerHealth += PotionHeal;
                                if (playerHealth > MaxHealth)
                                {
                                    playerHealth = MaxHealth;
                                }
                                message = "Вы выпили зелье";
                            }
                            else
                            {
                                message = "Зелий нет";
                            }
                            break;
                        case ConsoleKey.Q:
                            isExit = true;
                            break;
                        default:
                            message = "Неизвестная команда";
                            break;
                    }

                    // проверка границ поля и клетки монстра
                    if (newX != posX || newY != posY)
                    {
                        if (newX < 0 || newX >= MapWidth || newY < 0 || newY >= MapHeight)
                        {
                            message = "Там стена";
                        }
                        else if (monsterHealth > 0 && newX == monsterX && newY == monsterY)
                        {
                            message = "Там стоит монстр";
                        }
                        else
                        {
                            posX = newX;
                            posY = newY;
                        }
                    }
                }

                // монстр рядом если клетки отличаются ровно на 1 по одной оси
                int distX = posX - monsterX;
                if (distX < 0)
                {
                    distX = -distX;
                }
                int distY = posY - monsterY;
                if (distY < 0)
                {
                    distY = -distY;
                }
                nearMonster = monsterHealth > 0 && distX + distY == 1;

                // монстр бьет сам по таймеру, если отойти то удара не будет
                tick += 1;
                if (tick >= MonsterDelay)
                {
                    tick = 0;
                    if (nearMonster)
                    {
                        playerHealth -= monsterDamage;
                        message = $"{monsterName} ударил вас на {monsterDamage}";
                    }
                }

                // здоровье не уходит в минус
                if (playerHealth <= 0)
                {
                    playerHealth = 0;
                    if (revives > 0)
                    {
                        revives -= 1;
                        playerHealth = MaxHealth / 2;
                        posX = 0;
                        posY = 0;
                        message = "Вы возродились в начале уровня";
                    }
                    else
                    {
                        isDead = true;
                    }
                }

                if (monsterHealth == 0 && posX == ExitX && posY == ExitY)
                {
                    isWin = true;
                }

                // карта рисуется вложенными циклами
                Console.SetCursorPosition(0, 0);
                for (int i = 0; i < MapHeight; i++)
                {
                    for (int j = 0; j < MapWidth; j++)
                    {
                        if (j == posX && i == posY)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("H");
                        }
                        else if (monsterHealth > 0 && j == monsterX && i == monsterY)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("M");
                        }
                        else if (j == ExitX && i == ExitY)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("E");
                        }
                        else
                        {
                            Console.Write("#");
                        }
                        Console.ResetColor();
                    }
                    Console.WriteLine();
                }
                Console.SetCursorPosition(0, StatusRow);
                Console.WriteLine($"♡ {playerHealth,3}/{MaxHealth} ${gold,-5} зелья: {potions}  {monsterName}: {monsterHealth,-5}");
                Console.WriteLine($"{message,-50}");
                Console.WriteLine("WASD - идти, F - удар, H - зелье, Q - выход");

                Thread.Sleep(TickTime);
            }

            // итог партии
            Console.WriteLine();
            if (isWin)
            {
                Console.WriteLine("ПОБЕДА! Вы вышли из подземелья");
                if (questTaken)
                {
                    gold += reward;
                    Console.WriteLine($"Задание выполнено, +{reward} золота");
                }
            }
            else if (isDead)
            {
                Console.WriteLine("ПОРАЖЕНИЕ. Вы погибли");
            }
            else
            {
                Console.WriteLine("Вы вышли из игры, до встречи!");
            }
            Console.WriteLine($"Итоговый счет: {gold} золота");
            Console.WriteLine("Нажмите Enter");
            Console.ReadLine();
        }
    }
}
