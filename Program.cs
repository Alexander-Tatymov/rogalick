using System;
using System.Collections.Generic;

namespace RoguelikeGame
{
    
    class Weapon
    {
        public string Name { get; }
        public int Damage { get; }
        public int Durability { get; private set; }

        public bool IsBroken => Durability <= 0;

        public Weapon(string name, int damage, int durability)
        {
            Name = name;
            Damage = damage;
            Durability = durability;
        }

        
        public int Use()
        {
            if (IsBroken)
                return 0;

            Durability--;
            return Damage;
        }

        public override string ToString()
        {
            return $"{Name} (Дamage: {Damage}, Durability: {Durability})";
        }
    }

    
    class Aid
    {
        public string Name { get; }
        public int HealAmount { get; }

        public Aid(string name, int healAmount)
        {
            Name = name;
            HealAmount = healAmount;
        }

        public override string ToString()
        {
            return $"{Name} (+{HealAmount} HP)";
        }
    }

    // Класс игрока
    class Player
    {
        public string Name { get; }
        public int CurrentHealth { get; private set; }
        public int MaxHealth { get; }
        public List<Aid> Aids { get; }
        public Weapon Weapon { get; private set; }
        public int Score { get; private set; }

        public bool IsAlive => CurrentHealth > 0;

        public Player(string name, int maxHealth, Weapon weapon)
        {
            Name = name;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Weapon = weapon;
            Aids = new List<Aid>();
            Score = 0;
        }

       
        public bool UseAid()
        {
            if (Aids.Count == 0) return false;

            Aid aid = Aids[0];
            Aids.RemoveAt(0);

            int healAmount = aid.HealAmount;
            CurrentHealth += healAmount;
            if (CurrentHealth > MaxHealth)
                CurrentHealth = MaxHealth;

            Console.WriteLine($"{Name} использовал аптечку {aid.Name} и восстанавливает {healAmount} здоровья. Текущее здоровье: {CurrentHealth}/{MaxHealth}");
            return true;
        }

        
        public void Attack(Enemy enemy)
        {
            if (Weapon == null || Weapon.IsBroken)
            {
                Console.WriteLine($"{Name} не может атаковать, оружие сломано!");
                return;
            }

            int damage = Weapon.Use();

            Console.WriteLine($"{Name} атакует {enemy.Name} оружием {Weapon.Name}, нанося {damage} урона.");
            enemy.TakeDamage(damage);

            if (Weapon.IsBroken)
                Console.WriteLine($"{Name}'s weapon {Weapon.Name} сломано!");
        }

        
        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth < 0)
                CurrentHealth = 0;

            Console.WriteLine($"{Name} получает {damage} урона. Текущее здоровье: {CurrentHealth}/{MaxHealth}");
        }

        
        public void AddScore(int points)
        {
            Score += points;
        }

        
        public void ChangeWeapon(Weapon newWeapon)
        {
            Weapon = newWeapon;
            Console.WriteLine($"{Name} получил новое оружие: {Weapon}");
        }

        
        public void AddAid(Aid aid)
        {
            Aids.Add(aid);
            Console.WriteLine($"{Name} получил аптечку: {aid}");
        }
    }

    
    class Enemy
    {
        public string Name { get; }
        public int CurrentHealth { get; private set; }
        public int MaxHealth { get; }
        public Weapon Weapon { get; }

        public bool IsAlive => CurrentHealth > 0;

        public Enemy(string name, int maxHealth, Weapon weapon)
        {
            Name = name;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Weapon = weapon;
        }

        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth < 0)
                CurrentHealth = 0;

            Console.WriteLine($"{Name} получает {damage} урона. Текущее здоровье: {CurrentHealth}/{MaxHealth}");
        }

        public void Attack(Player player)
        {
            if (Weapon == null || Weapon.IsBroken)
            {
                Console.WriteLine($"{Name} не может атаковать, оружие сломано!");
                return;
            }

            int damage = Weapon.Damage; // для противника не уменьшаем прочность урона

            Console.WriteLine($"{Name} атакует {player.Name} оружием {Weapon.Name}, нанося {damage} урона.");
            player.TakeDamage(damage);
        }

        public override string ToString()
        {
            return $"{Name} (HP: {CurrentHealth}/{MaxHealth}, Weapon: {Weapon})";
        }
    }

    class Program
    {
        static Random random = new Random();

        static readonly string[] EnemyNames = { "Goblin", "Orc", "Skeleton", "Bandit", "Zombie" };
        static readonly string[] WeaponNames = { "Слабый меч", "Топор", "Лук", "Кинжал", "Посох" };
        static readonly string[] AidNames = { "Маленькая аптечка", "Средняя аптечка", "Большая аптечка" };

        static Weapon GetRandomWeapon()
        {
            string name = WeaponNames[random.Next(WeaponNames.Length)];
            int damage = random.Next(5, 20); // урон 5-20
            int durability = random.Next(1, 10); // прочность 1-10
            return new Weapon(name, damage, durability);
        }

        static Aid GetRandomAid()
        {
            int index = random.Next(AidNames.Length);
            string name = AidNames[index];
            int healAmount = index switch
            {
                0 => 20,
                1 => 40,
                2 => 60,
                _ => 20
            };
            return new Aid(name, healAmount);
        }

        static Enemy GenerateRandomEnemy()
        {
            string name = EnemyNames[random.Next(EnemyNames.Length)];
            int health = random.Next(1, 5);  // здоровье от 1 до 5
            Weapon weapon = GetRandomWeapon();
            return new Enemy(name, health, weapon);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Введите имя игрока:");
            string playerName = Console.ReadLine();

            Weapon initialWeapon = GetRandomWeapon();
            Player player = new Player(playerName, maxHealth: 100, weapon: initialWeapon);

            
            player.AddAid(GetRandomAid());

            Console.WriteLine($"Добро пожаловать, {player.Name}!");
            Console.WriteLine($"Начальное оружие: {player.Weapon}");
            Console.WriteLine($"Начальное здоровье: {player.CurrentHealth}/{player.MaxHealth}");
            Console.WriteLine();

            while (player.IsAlive)
            {
                Enemy enemy = GenerateRandomEnemy();
                Console.WriteLine($"Появился враг: {enemy}");


                while (enemy.IsAlive && player.IsAlive)
                {
                    Console.WriteLine();
                    Console.WriteLine("Выберите действие:");
                    Console.WriteLine("1. Атаковать");
                    Console.WriteLine("2. Использовать аптечку");
                    Console.WriteLine("3. Показать статус");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            player.Attack(enemy);
                            if (enemy.IsAlive)
                            {
                                enemy.Attack(player);
                            }
                            else
                            {
                                int scoreEarned = enemy.MaxHealth; 
                                player.AddScore(scoreEarned);
                                Console.WriteLine($"{player.Name} победил {enemy.Name} и получает {scoreEarned} очков! Текущий счет: {player.Score}");

                                
                                if (random.NextDouble() < 0.3)
                                {
                                    Weapon newWeapon = GetRandomWeapon();
                                    player.ChangeWeapon(newWeapon);
                                }

                               
                                if (random.NextDouble() < 0.3)
                                {
                                    Aid newAid = GetRandomAid();
                                    player.AddAid(newAid);
                                }
                            }
                            break;
                        case "2":
                            if (!player.UseAid())
                            {
                                Console.WriteLine("У вас нет аптечек.");
                            }
                            else
                            {
                                if (enemy.IsAlive)
                                    enemy.Attack(player);
                            }
                            break;
                        case "3":
                            Console.WriteLine($"{player.Name} - Здоровье: {player.CurrentHealth}/{player.MaxHealth}, Очки: {player.Score}");
                            Console.WriteLine($"Оружие: {player.Weapon}");
                            Console.WriteLine("Аптечки:");
                            if (player.Aids.Count == 0)
                                Console.WriteLine(" - нет аптечек");
                            else
                            {
                                foreach (var aid in player.Aids)
                                    Console.WriteLine($" - {aid}");
                            }
                            Console.WriteLine($"Враг: {enemy}");
                            break;
                        default:
                            Console.WriteLine("Некорректный выбор.");
                            break;
                    }

                    if (!player.IsAlive)
                    {
                        Console.WriteLine("Вы погибли. Игра окончена.");
                    }
                }

                Console.WriteLine();
                if (!player.IsAlive)
                    break;

                Console.WriteLine("Продолжаем дальше...");
            }

            Console.WriteLine($"Игра закончена. Ваш итоговый счет: {player.Score}");
            Console.WriteLine("Спасибо за игру!");
        }
    }
}