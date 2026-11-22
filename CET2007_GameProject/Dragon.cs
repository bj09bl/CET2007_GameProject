using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 5 boss enemy with high health, high defense, and heavy breath damage.
    /// </summary>
    internal class Dragon : Character
    {
        public Dragon(int id, string name = "Ancient Dragon") : base(id, name, health: 135, attackPower: 20, defencePower: 9)
        {
            Level = 5;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "blunt";
        public override string NormalAttackName => "Tail Whip";
        public override string SpecialDamageType => "fire";
        public override string SpecialAbilityName => "Dragon Breath";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} lashes out with a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int damage = (AttackPower + 12) - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        public override void UseSpecialAbility(Character target)
        {
            SpecialAbilityUsed = true;
            int damage = CalculateSpecialDamage(target);
            ExecuteColoredAttack($"{Name} unleashes its ", SpecialAbilityName, " aimed at", target, damage, SpecialDamageType);
        }
    }
}