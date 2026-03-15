using System;
using System.Collections.Generic;
using System.Text;

namespace SuperheroBattleArena
{
    class Warrior : BaseHero
    {
        public Warrior(string name, int health, int power) : base(name, health, power) { }

        public override void Attack(BaseHero target)
        {
            int damage = Power + 5;
            target.TakeDamage(damage);
            Console.WriteLine($"{Name} swings a sword at {target.Name}, dealing {damage} damage!");
            if (!target.IsAlive())
                Console.WriteLine($"{target.Name} has been defeated!");
        }
    }
}
