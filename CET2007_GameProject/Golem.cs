using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 3 construct enemy wielding frost and ice attacks.
    /// </summary>
    internal class Golem : Character
    {
        public Golem(int id, string name = "Ice Golem") : base(id, name, health: 95, attackPower: 18, defencePower: 9)
        {
            Level = 3;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "ice";
        public override string NormalAttackName => "Frost Fist";
        public override string SpecialDamageType => "ice";
        public override string SpecialAbilityName => "Ice Storm";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} slams a ", NormalAttackName, " into", target, damage, NormalDamageType);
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
            ExecuteColoredAttack($"{Name} summons an ", SpecialAbilityName, " over", target, damage, SpecialDamageType);
        }
    }
}