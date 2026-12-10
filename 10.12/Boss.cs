using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._12
{
    public class Boss : Enemy
    {
        public Boss(Enemy baseEnemy, double hpMult, double atkMult, double defMult, string bossName)
        {
            Name = bossName;
            MaxHP = (int)(baseEnemy.MaxHP * hpMult);
            CurrentHP = MaxHP;
            Attack = (int)(baseEnemy.Attack * atkMult);
            Defense = (int)(baseEnemy.Defense * defMult);
        }
        public override string SpecialAbility()
        {
            return "Особая способность босса";
        }
    }
}