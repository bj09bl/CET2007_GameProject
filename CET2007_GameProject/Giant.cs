using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 5 giant enemy using blunt stomps and piercing charges.
    /// </summary>
    internal class Giant : Character
    {
        public Giant(int id, string name = "Hill Giant") : base(id, name, health: 125, attackPower: 20, defencePower: 11)
        {
            Level = 5;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "blunt";
        public override string NormalAttackName => "Earthquake Stomp";
        public override string SpecialDamageType => "pierce";
        public override string SpecialAttackName => "Reckless Charge";
        public override double SpecialDamageMultiplier => 1.55;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} triggers an ", NormalAttackName, " against", target, damage, NormalDamageType);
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