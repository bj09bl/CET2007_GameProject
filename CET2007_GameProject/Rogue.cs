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
        public Rogue(int id, string name) : base(id, name, health: 100, attackPower: 18, defencePower: 8)
        {
        }

        public override string NormalAttackName => "Dagger Slash";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = AttackPower - target.DefencePower;
            if (normalDamage < 1) normalDamage = 1;

            target.TakeDamage(AttackPower);
            Console.WriteLine($"{Name} slashes with a dagger at {target.Name} for {normalDamage} damage!");
        }

        /// <summary>
        /// Rogue special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            int specialDamage = (AttackPower + 12) - target.DefencePower; // Adjust bonus damage as needed
            if (specialDamage < 1) specialDamage = 1;

            target.TakeDamage(AttackPower + 12);
            Console.WriteLine($"{Name} executes a Sneak Attack on {target.Name} for {specialDamage} damage!");
        }
        public override string SpecialAbilityName => "Sneak attack";
    }
}
