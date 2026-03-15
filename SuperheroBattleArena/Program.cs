namespace SuperheroBattleArena
{
    internal class Program
    {
        static void Main()
        {
            List<BaseHero> heroes = new List<BaseHero>
        {
            new Warrior("Thor", 100, 15),
            new Mage("Gandalf", 80, 20),
            new Archer("Legolas", 90, 18)
        };

            Console.WriteLine("=== Superhero Roster ===");
            foreach (var hero in heroes)
            {
                hero.Introduce();
            }

            Console.WriteLine("\n=== Battle Begins ===\n");

            heroes[0].Attack(heroes[1]); // Thor attacks Gandalf
            heroes[1].Attack(heroes[2]); // Gandalf attacks Legolas
            heroes[2].Attack(heroes[0]); // Legolas attacks Thor

            Console.WriteLine("\n=== Heroes Heal ===\n");
            heroes[0].Heal();        // default heal
            heroes[1].Heal(30);      // custom heal

            Console.WriteLine("\n=== Battle Ends ===\n");

            foreach (var hero in heroes)
            {
                hero.Introduce();
                Console.WriteLine(hero.IsAlive() ? "Status: Alive" : "Status: Defeated");
            }
        }
    }
}
