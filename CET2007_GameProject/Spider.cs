using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 1 venomous arachnid enemy with poison-based attacks.
    /// </summary>
    internal class Spider : Character
    {
        public Spider(int id, string name = "Cave Spider") : base(id, name, health: 60, attackPower: 15, defencePower: 6)
        {
            Level = 1;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "poison";
        public override string NormalAttackName => "Venomous Bite";
        public override string SpecialDamageType => "poison";
        public override string SpecialAttackName => "Poison Spit";
        public override double SpecialDamageMultiplier => 1.5;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} strikes with a ", NormalAttackName, " at", target, damage, NormalDamageType);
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
            ApplyColorToAttack($"{Name} launches ", SpecialAttackName, " at", target, damage, SpecialDamageType);
        }
    }
}