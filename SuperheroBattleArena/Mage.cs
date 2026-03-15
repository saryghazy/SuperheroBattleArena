using System;
using System.Collections.Generic;
using System.Text;

namespace SuperheroBattleArena
{
    class Mage : BaseHero
    {
        public Mage(string name, int health, int power) : base(name, health, power) { }

        public override void Attack(BaseHero target)
        {
            int damage = Power + 10;
            target.TakeDamage(damage);
            Console.WriteLine($"{Name} casts a fireball at {target.Name}, dealing {damage} damage!");
            if (!target.IsAlive())
                Console.WriteLine($"{target.Name} has been defeated!");
        }
    }
}
