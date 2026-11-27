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
        public Goblin(int id, string name = "Goblin Scout") : base(id, name, health: 55, attackPower: 14, defencePower: 5)
        {
            Level = 1;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "slash";
        public override string NormalAttackName => "Frenzied Attack";
        public override string SpecialDamageType => "poison";
        public override string SpecialAttackName => "Acid Arrow";
        public override double SpecialDamageMultiplier => 1.45;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} unleashes a ", NormalAttackName, " at", target, damage, NormalDamageType);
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
            ApplyColorToAttack($"{Name} executes a ", SpecialAttackName, " on", target, damage, SpecialDamageType);
        }
    }
}