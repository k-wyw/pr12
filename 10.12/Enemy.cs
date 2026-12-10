using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._12
{
    public abstract class Enemy
    {
        public string Name { get; set; }
        public int MaxHP { get; set; }
        public int CurrentHP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }

        public abstract string SpecialAbility();
        public bool IsDead
        {
            get { return CurrentHP <= 0; }
        }
    }

    public class Goblin : Enemy
    {
        public Goblin()
        {
            Name = "Гоблин"; MaxHP = 30; CurrentHP = 30; Attack = 12; Defense = 3;
        }
        public override string SpecialAbility()
        {
            return "Шанс крита 20%";
        }
    }

    public class Skeleton : Enemy
    {
        public Skeleton()
        {
            Name = "Скелет"; MaxHP = 40; CurrentHP = 40; Attack = 10; Defense = 5;
        }
        public override string SpecialAbility()
        {
            return "Игнорирует броню";
        }
    }

    public class Mage : Enemy
    {
        public Mage()
        {
            Name = "Маг"; MaxHP = 25; CurrentHP = 25; Attack = 15; Defense = 2;
        }
        public override string SpecialAbility()
        {
            return "Шанс заморозки 15%";
        }
    }
}