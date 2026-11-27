using System;

class Program
{
    static void Main()
    {
        // Windows konsolunda emojiler görünsün
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Objelerden oluşan dizi
        Hero[] heroes = new Hero[5];

        // 5 obje new ile oluşturuluyor
        heroes[0] = new Hero("Mira", 100, 15);
        heroes[1] = new Hero("Kai", 100, 14);
        heroes[2] = new Hero("Leo", 100, 16);
        heroes[3] = new Hero("Nova", 100, 13);
        heroes[4] = new Hero("Rex", 100, 17);

        // Alanları dışarıdan nokta ile değiştirme örneği
        heroes[3].power = 18;
        heroes[1].name = "Kai";
        heroes[4].hp = 100;

        // Metotları Program'dan nokta ile kullanma örneği
        heroes[0].TakeDamage(10);
        heroes[0].ShowInfo();
        heroes[0].Heal();

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1) List 2) Duel 3) Heal 4) Champion");
            Console.WriteLine("0) Exit");
            Console.Write("> ");

            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ListAll(heroes);
                    break;
                case 2:
                    Duel(heroes);
                    break;
                case 3:
                    HealAll(heroes);
                    break;
                case 4:
                    Champion(heroes);
                    break;
                case 0:
                    running = false;
                    Console.WriteLine("Bye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void ListAll(Hero[] heroes)
    {
        for (int i = 0; i < heroes.Length; i++)
        {
            Console.Write($"{i}) ");
            heroes[i].ShowInfo();
        }
    }

    static void Duel(Hero[] heroes)
    {
        int a = ReadIndex("Hero 1 (0-4)? ", heroes.Length);
        int b = ReadIndex("Hero 2? ", heroes.Length);

        if (a == b)
        {
            Console.WriteLine("A hero can't fight itself.");
            return;
        }

        Hero h1 = heroes[a];
        Hero h2 = heroes[b];

        if (!h1.IsAlive() || !h2.IsAlive())
        {
            Console.WriteLine("Both heroes must be alive. Use Heal first.");
            return;
        }

        // Biri düşene kadar sırayla vuruşurlar
        while (h1.IsAlive() && h2.IsAlive())
        {
            h1.Attack(h2);
            if (h2.IsAlive())
            {
                h2.Attack(h1);
            }
        }

        Hero winner;
        if (h1.IsAlive())
        {
            winner = h1;
        }
        else
        {
            winner = h2;
        }

        winner.wins++;
        Console.WriteLine($"🏆 {winner.name} wins! (wins: {winner.wins})");
    }

    static void HealAll(Hero[] heroes)
    {
        for (int i = 0; i < heroes.Length; i++)
        {
            heroes[i].Heal();
        }
        Console.WriteLine("All heroes healed.");
    }

    static void Champion(Hero[] heroes)
    {
        Hero best = heroes[0];
        for (int i = 1; i < heroes.Length; i++)
        {
            if (heroes[i].wins > best.wins)
            {
                best = heroes[i];
            }
        }
        Console.WriteLine($"👑 Champion: {best.name} (wins: {best.wins})");
    }

    // int.TryParse ile güvenli giriş
    static int ReadIndex(string prompt, int count)
    {
        while (true)
        {
            Console.Write(prompt);
            int index;
            if (int.TryParse(Console.ReadLine(), out index) && index >= 0 && index < count)
            {
                return index;
            }
            Console.WriteLine($"Enter a number between 0 and {count - 1}.");
        }
    }
}
