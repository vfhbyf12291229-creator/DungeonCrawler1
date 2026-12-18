using System;

class Program
{
    static void Main()
    {
        string[] commandList = { "СВЕТ", "РЕМОНТ", "МАСЛО", "МОРЕ", "КОМАНДЫ", "ВЫХОД" };
        string[] hourNames = { "Рассвет", "Утро", "Полдень", "Закат", "Ночь" };

        Console.WriteLine("=== СИМУЛЯТОР ДЕЖУРНОГО МАЯКА ===");
        Console.WriteLine("Смена: 5 часов. Следи за лампой и морем.");
        Console.WriteLine("Команды: " + string.Join(" | ", commandList));

        int oil = 50;
        int lampPower = 100;
        int repairs = 0;
        int sightings = 0;
        int warnings = 0;
        bool lampBroken = false;
        bool interrupted = false;

        for (int hour = 1; hour <= 5; hour++)
        {
            Console.WriteLine("\n--- Час " + hour + " ---");
            Console.WriteLine("Время суток: " + hourNames[hour - 1]);
            Console.WriteLine("Масло: " + oil + "% | Лампа: " + lampPower + "% | Ремонтов: " + repairs);

            if (lampBroken)
                Console.WriteLine("Внимание: лампа неисправна! Нужен РЕМОНТ.");

            Console.Write("Команда: ");
            string input = Console.ReadLine();
            if (input == null)
                return;

            input = input.Trim().ToUpper();
            if (input == "ВЫХОД")
            {
                Console.WriteLine("Смена прервана досрочно.");
                interrupted = true;
                break;
            }

            if (input == "СВЕТ")
            {
                if (lampBroken)
                    Console.WriteLine("Сначала почини лампу.");
                else if (oil < 5)
                    Console.WriteLine("Не хватает масла.");
                else
                {
                    lampPower += 10;
                    oil -= 5;
                    Console.WriteLine("Лампа усилена. Яркость: " + lampPower + "%");
                }
            }
            else if (input == "РЕМОНТ")
            {
                repairs++;
                lampBroken = false;
                Console.WriteLine("Лампа отремонтирована. Ремонтов: " + repairs);
            }
            else if (input == "МАСЛО")
            {
                oil += 20;
                if (oil > 100)
                    oil = 100;
                Console.WriteLine("Масло долито. Запас: " + oil + "%");
            }
            else if (input == "МОРЕ")
            {
                sightings++;
                if (lampPower < 50 || lampBroken)
                {
                    warnings++;
                    Console.WriteLine("Корабль не видит луч! Предупреждений: " + warnings);
                }
                else
                    Console.WriteLine("Корабль замечен. Всего: " + sightings);
            }
            else if (input == "КОМАНДЫ")
            {
                string joined = string.Join(", ", commandList);
                string[] parts = joined.Split(',');
                Console.WriteLine("Доступно команд: " + parts.Length);
                Console.WriteLine(joined);
            }
            else
            {
                Console.WriteLine("Неизвестная команда. Попробуй ещё раз.");
                hour--;
                continue;
            }

            if (lampBroken && input != "РЕМОНТ")
            {
                warnings++;
                Console.WriteLine("Лампа не отремонтирована. Предупреждений: " + warnings);
            }

            if (oil == 0)
            {
                lampBroken = true;
                Console.WriteLine("Масло закончилось! Лампа гаснет.");
            }
        }

        Console.WriteLine("\n=== КОНЕЦ СМЕНЫ ===");
        if (repairs >= 2)
            Console.WriteLine("Лампа в отличном состоянии!");
        else
            Console.WriteLine("Лампу надо было ремонтировать чаще.");

        int score = sightings * 10 + repairs * 5 + lampPower - warnings * 20;
        if (warnings > 5)
        {
            Console.WriteLine("Смена провалена.");
            score = 0;
        }
        Console.WriteLine("Итоговый счёт: " + score);

        if (interrupted || warnings > 5)
            return;

        Console.Write("Введи пароль смены: ");
        string pass = Console.ReadLine();
        if (pass != null && pass.Trim().ToUpper() == "LIGHTHOUSE_KEEPER")
            Console.WriteLine("Смена принята! Марат гордится тобой.");
        else
            Console.WriteLine("Пароль неверный. Перечитай последнюю записку.");
    }
}
