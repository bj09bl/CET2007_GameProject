using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CET2007_GameProject
{
    internal class Demon : Character
    {
        /// <summary>
        /// Level 5 fiendish knight wielding fire and radiant abilities.
        /// </summary>
        public Demon(int id, string name = "Demon Knight") : base(id, name, health: 130, attackPower: 21, defencePower: 12)
        {
            Level = 5;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "fire";
        public override string NormalAttackName => "Flame Blade";
        public override string SpecialDamageType => "radiant";
        public override string SpecialAbilityName => "Sun Beam";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} swings a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int specialDamage = (int)Math.Round(AttackPower * 1.65);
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
            ExecuteColoredAttack($"{Name} channels a ", SpecialAbilityName, " onto", target, damage, SpecialDamageType);
        }
    }
}