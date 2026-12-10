using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._12
{
    public class Player
    {
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public Weapon CurrentWeapon { get; set; }
        public Armor CurrentArmor { get; set; }

        public int Floor { get; set; }
        public Player()
        {
            HP = 100;
            MaxHP = 100;
        }

        public void TakeDamage(int damage)
        {
            HP -= damage;
            if (HP < 0) HP = 0;
        }

        public void HealFull()
        {
            HP = MaxHP;
        }
    }
}