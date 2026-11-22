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
        public Goblin(int id, string name = "Goblin Brute") : base(id, name, health: 60, attackPower: 14, defencePower: 5)
        {
            Level = 1;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "blunt";
        public override string NormalAttackName => "Club Smash";
        public override string SpecialDamageType => "slash";
        public override string SpecialAbilityName => "Frenzied Attack";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} swings a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int damage = (AttackPower + 8) - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        public override void UseSpecialAbility(Character target)
        {
            SpecialAbilityUsed = true;
            int damage = CalculateSpecialDamage(target);
            ExecuteColoredAttack($"{Name} performs a ", SpecialAbilityName, " on", target, damage, SpecialDamageType);
        }
    }
}

 
