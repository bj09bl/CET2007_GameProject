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
        public override string SpecialAttackName => "Lightning Bolt";
        public override double SpecialDamageMultiplier => 1.7;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} casts a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override void UseSpecialAttack(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAttackName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int damage = CalculateSpecialDamage(target);
            ApplyColorToAttack($"{Name} calls down a ", SpecialAttackName, " on", target, damage, SpecialDamageType);
        }
    }
}