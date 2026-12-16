using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Dungeon04_Massivy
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
            const int TickTime = 100;
            const int MonsterDelay = 10;
            // сколько последних сообщений хранит лог
            const int LogSize = 4;

            int playerHealth = MaxHealth, gold = 0, posX = 0, posY = 0;
            int revives = 1;
            int monsterX = 6, monsterY = 2;
            string monsterName = "Гоблин";
            int monsterHealth = 40, monsterDamage = 10, reward = 30;

            // инвентарь героя, пустая строка это пустой слот
            string[] inventory = { "меч", "зелье", "зелье", "" };

            // лог последних событий
            string[] log = new string[LogSize];
            for (int i = 0; i < log.Length; i++)
            {
                log[i] = "";
            }

            // карта, заполняю её стенами
            char[,] map = new char[MapHeight, MapWidth];
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    map[i, j] = '#';
                }
            }
            // выход в правом нижнем углу
            int exitX = map.GetLength(1) - 1;
            int exitY = map.GetLength(0) - 1;
            map[exitY, exitX] = 'E';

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

            bool isWin = false;
            bool isDead = false;
            bool isExit = false;
            int tick = 0;
            bool nearMonster = false;

            while (!isWin && !isDead && !isExit)
            {
                // сообщение этого шага, потом оно попадет в лог
                string message = "";
                int newX = posX, newY = posY;
                bool attack = false;
                bool usePotion = false;

                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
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
                            attack = true;
                            break;
                        case ConsoleKey.H:
                            usePotion = true;
                            break;
                        case ConsoleKey.Q:
                            isExit = true;
                            break;
                        case ConsoleKey.Enter:
                            // ввод команды текстом, пока печатаю игра стоит
                            Console.SetCursorPosition(0, StatusRow + LogSize + 3);
                            Console.Write("Команда (attack имя / use зелье / exit): ");
                            string input = Console.ReadLine();
                            Console.Clear();
                            // Trim убирает пробелы по краям, ToLower делает буквы маленькими, Split делит на слова
                            string[] words = input.Trim().ToLower().Split(' ');
                            if (words[0] == "attack")
                            {
                                if (words.Length > 1 && words[1] == monsterName.ToLower())
                                {
                                    attack = true;
                                }
                                else
                                {
                                    message = "Такого монстра рядом нет";
                                }
                            }
                            else if (words[0] == "use" && words.Length > 1 && words[1] == "зелье")
                            {
                                usePotion = true;
                            }
                            else if (words[0] == "exit")
                            {
                                isExit = true;
                            }
                            else
                            {
                                message = "Неизвестная команда";
                            }
                            break;
                        default:
                            message = "Неизвестная команда";
                            break;
                    }
                }

                // удар героя
                if (attack)
                {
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
                }

                // зелье берем из инвентаря
                if (usePotion)
                {
                    int slot = -1;
                    for (int i = 0; i < inventory.Length; i++)
                    {
                        if (inventory[i] == "зелье")
                        {
                            slot = i;
                        }
                    }
                    if (slot == -1)
                    {
                        message = "Зелий нет";
                    }
                    else
                    {
                        inventory[slot] = "";
                        playerHealth += PotionHeal;
                        if (playerHealth > MaxHealth)
                        {
                            playerHealth = MaxHealth;
                        }
                        message = "Вы выпили зелье";
                    }
                }

                // движение, границы беру из размеров массива
                if (newX != posX || newY != posY)
                {
                    if (newX < 0 || newX >= map.GetLength(1) || newY < 0 || newY >= map.GetLength(0))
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

                // монстр бьет сам по таймеру
                tick += 1;
                if (tick >= MonsterDelay)
                {
                    tick = 0;
                    if (nearMonster)
                    {
                        playerHealth -= monsterDamage;
                        message = message + " " + monsterName + " ударил вас на " + monsterDamage;
                    }
                }

                if (playerHealth <= 0)
                {
                    playerHealth = 0;
                    if (revives > 0)
                    {
                        revives -= 1;
                        playerHealth = MaxHealth / 2;
                        posX = 0;
                        posY = 0;
                        message = message + " Вы возродились в начале уровня";
                    }
                    else
                    {
                        isDead = true;
                    }
                }

                if (monsterHealth == 0 && posX == exitX && posY == exitY)
                {
                    isWin = true;
                }

                // сообщение добавляю в конец лога, старые сдвигаются вверх
                if (message != "")
                {
                    for (int i = 0; i < log.Length - 1; i++)
                    {
                        log[i] = log[i + 1];
                    }
                    log[log.Length - 1] = message;
                }

                // отрисовка карты
                Console.SetCursorPosition(0, 0);
                for (int i = 0; i < map.GetLength(0); i++)
                {
                    for (int j = 0; j < map.GetLength(1); j++)
                    {
                        char symbol = map[i, j];
                        if (monsterHealth > 0 && j == monsterX && i == monsterY)
                        {
                            symbol = 'M';
                        }
                        if (j == posX && i == posY)
                        {
                            symbol = 'H';
                        }
                        if (symbol == 'H')
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                        }
                        else if (symbol == 'M')
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                        }
                        else if (symbol == 'E')
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                        }
                        Console.Write(symbol);
                        Console.ResetColor();
                    }
                    Console.WriteLine();
                }

                // строка состояния и инвентарь
                Console.SetCursorPosition(0, StatusRow);
                Console.Write($"♡ {playerHealth,3}/{MaxHealth} ${gold,-5} {monsterName}: {monsterHealth,-5} Инвентарь: ");
                foreach (var item in inventory)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine("          ");
                for (int i = 0; i < log.Length; i++)
                {
                    Console.WriteLine($"{log[i],-70}");
                }
                Console.WriteLine("WASD - идти, F - удар, H - зелье, Enter - команда, Q - выход");

                Thread.Sleep(TickTime);
            }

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
