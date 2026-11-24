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
        public override string SpecialAbilityName => "Poison Spit";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} strikes with a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int specialDamage = (int)Math.Round(AttackPower * 1.5);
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
            ExecuteColoredAttack($"{Name} launches ", SpecialAbilityName, " at", target, damage, SpecialDamageType);
        }
    }
}