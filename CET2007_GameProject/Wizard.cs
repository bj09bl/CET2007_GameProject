using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Wizard character with low health but powerful damage-dealing spells.
    /// </summary>
    internal class Wizard : Character
    {
        /// <summary>
        /// Initializes a new instance of the Wizard class with unique stats.
        /// </summary>
        public Wizard(int id, string name) : base(id, name, health: 75, attackPower: 25, defencePower: 3)
        {
        }

        /// <summary>
        /// Wizard special ability: casts a fireball spell at the target.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            Console.WriteLine($"{Name} casts an arcane spell and launches a Fireball at {target.Name}!");
            target.TakeDamage(AttackPower + 10); // Heavy magical damage
        }
    }
}
