using System;
using System.Collections.Generic;
using System.Text;

namespace SuperheroBattleArena
{
    abstract class BaseHero
    {
        private int health;
        private int power;

        public string Name { get; private set; }
        public int Health
        {
            get => health;
            protected set => health = value < 0 ? 0 : value;
        }
        public int Power
        {
            get => power;
            protected set => power = value < 0 ? 0 : value;
        }

        public BaseHero(string name, int health, int power)
        {
            Name = name;
            Health = health;
            Power = power;
        }

        public void Introduce()
        {
            Console.WriteLine($"Hi, I'm {Name}! HP: {Health}, Power: {Power}");
        }

        public abstract void Attack(BaseHero target);

        public void Heal()
        {
            Heal(20);
        }

        public void Heal(int amount)
        {
            Health += amount;
            Console.WriteLine($"{Name} healed {amount} HP! Current HP: {Health}");
        }

        public bool IsAlive()
        {
            return Health > 0;
        }

        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health < 0) Health = 0;
        }
    }
}
