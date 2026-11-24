using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Rogue character with high attack power and low defence power.
    /// </summary>
    internal class Rogue : Character
    {
        /// <summary>
        /// Initializes a new instance of the Rogue class with unique stats.
        /// </summary>
        public Rogue(int id, string name) : base(id, name, health: 55, attackPower: 15, defencePower: 6)
        {
        }

        public override string NormalDamageType => "pierce";
        public override string NormalAttackName => "Dagger Slash";
        public override string SpecialDamageType => "poison";
        public override string SpecialAbilityName => "Sneak attack";

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} strikes with a ", NormalAttackName, " at", target, damage, NormalDamageType);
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

        /// <summary>
        /// Rogue special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAbilityName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int damage = CalculateSpecialDamage(target);
            ExecuteColoredAttack($"{Name} executes a ", SpecialAbilityName, " on", target, damage, SpecialDamageType);
        }
    }
}
