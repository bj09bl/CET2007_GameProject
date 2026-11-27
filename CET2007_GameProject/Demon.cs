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
        public override string SpecialAttackName => "Sun Beam";
        public override double SpecialDamageMultiplier => 1.65;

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
            ApplyColorToAttack($"{Name} channels a ", SpecialAttackName, " onto", target, damage, SpecialDamageType);
        }
    }
}