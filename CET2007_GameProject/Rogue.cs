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
        public override string SpecialAttackName => "Sneak attack";
        public override double SpecialDamageMultiplier => 1.65;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} strikes with a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        /// <summary>
        /// Rogue special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAttack(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAttackName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int damage = CalculateSpecialDamage(target);
            ApplyColorToAttack($"{Name} executes a ", SpecialAttackName, " on", target, damage, SpecialDamageType);
        }
    }
}