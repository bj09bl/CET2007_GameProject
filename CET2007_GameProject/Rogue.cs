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
        public Rogue(int id, string name) : base(id, name, health: 100, attackPower: 24, defencePower: 10)
        {
        }

        public override string NormalAttackName => "Dagger Slash";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            Console.WriteLine($"{Name} slashes with a dagger at {target.Name} for {normalDamage} damage!");
            target.TakeDamage(normalDamage);
        }

        public override string SpecialAbilityName => "Sneak attack";

        public override int CalculateSpecialDamage(Character target)
        {
            int damage = (AttackPower + 15) - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>
        /// Rogue special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            if (SpecialAbilityUsed)
            {
                Console.WriteLine($"{Name} has already used {SpecialAbilityName} this battle!");
                return;
            }

            SpecialAbilityUsed = true;
            int specialDamage = CalculateSpecialDamage(target);
            Console.WriteLine($"{Name} executes a Sneak Attack on {target.Name} for {specialDamage} damage!");
            target.TakeDamage(specialDamage);
        }
    }
}
