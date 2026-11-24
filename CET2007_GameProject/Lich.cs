using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 5 spellcaster enemy combining necrotic and lightning attacks.
    /// </summary>
    internal class Lich : Character
    {
        public Lich(int id, string name = "Undead Sorceror") : base(id, name, health: 120, attackPower: 19, defencePower: 10)
        {
            Level = 5;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "necrotic";
        public override string NormalAttackName => "Ray of Sickness";
        public override string SpecialDamageType => "lightning";
        public override string SpecialAbilityName => "Lightning Bolt";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} casts a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int specialDamage = (int)Math.Round(AttackPower * 1.7);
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
            ExecuteColoredAttack($"{Name} calls down a ", SpecialAbilityName, " on", target, damage, SpecialDamageType);
        }
    }
}