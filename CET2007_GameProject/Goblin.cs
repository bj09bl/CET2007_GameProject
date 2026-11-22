using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 1 starter enemy with low defense and moderate attack power.
    /// </summary>
    internal class Goblin : Character
    {
        public Goblin(int id, string name = "Goblin Brute") : base(id, name, health: 60, attackPower: 14, defencePower: 5)
        {
            Level = 1;
        }

        public override bool ShowExperience => false;

        public override string NormalAttackName => "Club Smash";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            Console.WriteLine($"{Name} swings a heavy {NormalAttackName} at {target.Name} for {normalDamage} damage!");
            target.TakeDamage(normalDamage);
        }

        public override string SpecialAbilityName => "Frenzied Attack";

        public override int CalculateSpecialDamage(Character target)
        {
            int damage = (AttackPower + 8) - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }
        public override void UseSpecialAbility(Character target)
        {
            if (SpecialAbilityUsed)
            {
                Console.WriteLine($"{Name} has already used {SpecialAbilityName} this battle!");
                return;
            }

            SpecialAbilityUsed = true;
            int specialDamage = CalculateSpecialDamage(target);
            Console.WriteLine($"{Name} performs a {SpecialAbilityName} on {target.Name} for {specialDamage} damage!");
            target.TakeDamage(specialDamage);
        }
    }
}

 
