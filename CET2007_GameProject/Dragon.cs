using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 7 boss enemy with high stats, blunt tail attacks, and fire breath.
    /// </summary>
    internal class Dragon : Character
    {
        public Dragon(int id, string name = "Ancient Dragon") : base(id, name, health: 180, attackPower: 23, defencePower: 14)
        {
            Level = 7;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "pierce";
        public override string NormalAttackName => "Jagged Bite";
        public override string SpecialDamageType => "fire";
        public override string SpecialAttackName => "Dragon Breath";
        public override double SpecialDamageMultiplier => 1.7;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} lashes out with a ", NormalAttackName, " at", target, damage, NormalDamageType);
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
            ApplyColorToAttack($"{Name} unleashes its ", SpecialAttackName, " aimed at", target, damage, SpecialDamageType);
        }
    }
}