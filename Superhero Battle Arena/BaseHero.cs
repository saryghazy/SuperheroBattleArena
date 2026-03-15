namespace Superhero_Battle_Arena
{
    using System;

    // الفئة الأساسية المجردة
    abstract class BaseHero
    {
        // حقول خاصة (Encapsulation)
        private int health;
        private int power;

        // خصائص عامة للوصول للحقول
        public string Name { get; private set; }
        public int Health
        {
            get => health;
            protected set => health = value < 0 ? 0 : value; // لا يقل عن صفر
        }
        public int Power
        {
            get => power;
            protected set => power = value < 0 ? 0 : value;
        }

        // الباني (Constructor)
        public BaseHero(string name, int health, int power)
        {
            Name = name;
            Health = health;
            Power = power;
        }

        // طريقة مشتركة
        public void Introduce()
        {
            Console.WriteLine($"مرحبًا! أنا {Name}! الصحة: {Health}, القوة: {Power}");
        }

        // طريقة مجردة (Abstract) لتطبيق الهجوم
        public abstract void Attack(BaseHero target);

        // تعدد الأشكال (Polymorphism) لطريقة الشفاء
        public void Heal()
        {
            Heal(20); // الشفاء الافتراضي
        }

        public void Heal(int amount)
        {
            Health += amount;
            Console.WriteLine($"{Name} تعافى {amount} نقطة صحة! الصحة الحالية: {Health}");
        }

        // التحقق إذا كان البطل حيًا
        public bool IsAlive()
        {
            return Health > 0;
        }
    }
}
