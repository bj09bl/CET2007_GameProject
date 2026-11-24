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
        public override string SpecialAbilityName => "Feral Bite";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} lunges with a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int specialDamage = (int)Math.Round(AttackPower * 1.4);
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
            ExecuteColoredAttack($"{Name} sinks in a ", SpecialAbilityName, " on", target, damage, SpecialDamageType);
        }
    }
}