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
        public override string SpecialAttackName => "Crushing Blow";
        public override double SpecialDamageMultiplier => 1.45;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} swings a ", NormalAttackName, " at", target, damage, NormalDamageType);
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
            ApplyColorToAttack($"{Name} delivers a ", SpecialAttackName, " to", target, damage, SpecialDamageType);
        }
    }
}