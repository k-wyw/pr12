using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._12
{
    public abstract class Item
    {
        public string Name { get; set; }

        public Item()
        {
            Name = string.Empty;
        }
    }

    public class Weapon : Item
    {
        public int Damage { get; set; }
        public int CritChance { get; set; }
    }

    public class Armor : Item
    {
        public int Defense { get; set; }
        public int DodgeChance { get; set; }
    }
}