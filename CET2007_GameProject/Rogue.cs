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

        /// <summary>
        /// Rogue special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            Console.WriteLine($"{Name} slips into the shadows and executes a Backstab on {target.Name}!");
            target.TakeDamage(AttackPower + 10);
        }
    }
}
