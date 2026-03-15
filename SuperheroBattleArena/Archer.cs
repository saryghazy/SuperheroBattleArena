using System;
using System.Collections.Generic;
using System.Text;

namespace SuperheroBattleArena
{
    class Archer : BaseHero
    {
        public Archer(string name, int health, int power) : base(name, health, power) { }

        public override void Attack(BaseHero target)
        {
            int damage = Power + 7;
            target.TakeDamage(damage);
            Console.WriteLine($"{Name} shoots an arrow at {target.Name}, dealing {damage} damage!");
            if (!target.IsAlive())
                Console.WriteLine($"{target.Name} has been defeated!");
        }
    }
}
