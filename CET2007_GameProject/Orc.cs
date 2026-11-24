using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 3 heavy blunt bruiser with crushing melee strikes.
    /// </summary>
    internal class Orc : Character
    {
        public Orc(int id, string name = "Orc Brute") : base(id, name, health: 90, attackPower: 17, defencePower: 8)
        {
            Level = 3;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "blunt";
        public override string NormalAttackName => "Club Smash";
        public override string SpecialDamageType => "blunt";
        public override string SpecialAbilityName => "Crushing Blow";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} swings a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int specialDamage = (int)Math.Round(AttackPower * 1.45);
            int damage = specialDamage - target.DefencePower;

            if (damage < 1)
            {
                return 1;
            }
            else
            {
                return damage;
            }
        }

        public override void UseSpecialAbility(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAbilityName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int damage = CalculateSpecialDamage(target);
            ExecuteColoredAttack($"{Name} delivers a ", SpecialAbilityName, " to", target, damage, SpecialDamageType);
        }
    }
}