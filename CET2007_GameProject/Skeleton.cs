using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 3 mid-tier enemy with tougher armor and stronger attacks than the Goblin.
    /// </summary>
    internal class Skeleton : Character
    {
        public Skeleton(int id, string name = "Skeleton Warrior") : base(id, name, health: 85, attackPower: 16, defencePower: 7)
        {
            Level = 3;
        }

        public override bool ShowExperience => false;

        public override string NormalAttackName => "Bone Slash";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            Console.WriteLine($"{Name} slashes with a {NormalAttackName} at {target.Name} for {normalDamage} damage!");
            target.TakeDamage(normalDamage);
        }

        public override string SpecialAbilityName => "Shadow Strike";
        public override int CalculateSpecialDamage(Character target)
        {
            int damage = (AttackPower + 10) - target.DefencePower;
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
            Console.WriteLine($"{Name} unleashes a {SpecialAbilityName} on {target.Name} for {specialDamage} damage!");
            target.TakeDamage(specialDamage);
        }
    }
}
