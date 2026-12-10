using System;

namespace _10._12
{
    public class BattleManager
    {
        private Random _rnd = new Random();

        public string PlayerAttack(Player player, Enemy enemy)
        {
            int baseDamage = (player.CurrentWeapon != null) ? player.CurrentWeapon.Damage : 5;
            int damage = baseDamage - enemy.Defense;
            if (damage < 1) damage = 1;

            int critChance = (player.CurrentWeapon != null) ? player.CurrentWeapon.CritChance : 0;
            if (_rnd.Next(1, 101) <= critChance)
            {
                damage *= 2;
                enemy.CurrentHP -= damage;
                return "КРИТ! Вы нанесли " + enemy.Name + " " + damage + " урона!";
            }

            enemy.CurrentHP -= damage;
            return "Вы ударили " + enemy.Name + " на " + damage + " урона.";
        }

        public string PlayerDefend(Player player, Enemy enemy)
        {
            if (_rnd.Next(1, 101) <= 40)
            {
                return "Вы полностью уклонились от атаки врага!";
            }

            int defense = (player.CurrentArmor != null) ? player.CurrentArmor.Defense : 0;
            double blockPercent = _rnd.NextDouble() * 0.3 + 0.7; 
            int blockedAmount = (int)(defense * blockPercent);

            int incomingDamage = enemy.Attack - blockedAmount;
            if (incomingDamage < 1) incomingDamage = 1;

            player.TakeDamage(incomingDamage);
            return "Вы заблокировали часть удара. Получено " + incomingDamage + " урона.";
        }

        public string EnemyAttack(Player player, Enemy enemy)
        {
            int defense = (player.CurrentArmor != null) ? player.CurrentArmor.Defense : 0;
            int damage = enemy.Attack - defense;

            if (enemy is Skeleton) damage = enemy.Attack; // Скелет игнорирует броню
            if (damage < 1) damage = 1;

            if (enemy is Goblin && _rnd.Next(1, 101) <= 20)
            {
                damage *= 2;
                player.TakeDamage(damage);
                return enemy.Name + " нанес КРИТИЧЕСКИЙ удар на " + damage + " урона!";
            }

            if (enemy is Mage && _rnd.Next(1, 101) <= 15)
            {
                player.TakeDamage(damage);
                return enemy.Name + " заморозил вас! Вы получили " + damage + " урона и пропустите следующий ход.";
            }

            player.TakeDamage(damage);
            return enemy.Name + " атаковал вас на " + damage + " урона.";
        }
    }
}