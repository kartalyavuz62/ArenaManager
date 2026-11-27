using System;

public class Hero
{
    // Public alanlar
    public string name;
    public int hp;
    public int power;
    public int wins;

    // Sabit maksimum can (Heal için)
    public int maxHp = 100;

    // Paylaşılan rastgele sayı üreteci
    private static Random rng = new Random();

    // ⭐ Ekstra: constructor
    public Hero(string name, int hp, int power)
    {
        this.name = name;
        this.hp = hp;
        this.power = power;
        this.maxHp = hp;
        this.wins = 0;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"{name} | HP: {hp}/{maxHp} | Power: {power} | Wins: {wins}");
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp < 0)
        {
            hp = 0; // hp asla 0'ın altına inmez
        }
    }

    public void Heal()
    {
        hp = maxHp;
    }

    public bool IsAlive()
    {
        return hp > 0;
    }

    // ⭐ Ekstra: bir obje başka bir objeyi kullanıyor
    public void Attack(Hero target)
    {
        int damage = power + rng.Next(-5, 6); // power ± 5
        if (damage < 0)
        {
            damage = 0;
        }
        target.TakeDamage(damage);
        Console.WriteLine($"{name} hits {target.name}: -{damage} ({target.name} ❤ {target.hp})");
    }
}
