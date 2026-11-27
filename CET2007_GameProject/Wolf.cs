using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal class Wolf : Character
    {
        /// <summary>
        /// Level 1 beast enemy with agile claw and bite attacks.
        /// </summary>
        public Wolf(int id, string name = "Scrawny Wolf") : base(id, name, health: 50, attackPower: 13, defencePower: 4)
        {
            Level = 1;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "slash";
        public override string NormalAttackName => "Savage Attack";
        public override string SpecialDamageType => "necrotic";
        public override string SpecialAttackName => "Feral Bite";
        public override double SpecialDamageMultiplier => 1.4;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} lunges with a ", NormalAttackName, " at", target, damage, NormalDamageType);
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
            ApplyColorToAttack($"{Name} sinks in a ", SpecialAttackName, " on", target, damage, SpecialDamageType);
        }
    }
}