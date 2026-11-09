using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Paladin character with high defense and health.
    /// </summary>
    internal class Paladin : Character
    {
        /// <summary>
        /// Initializes a new instance of the Paladin class with unique stats.
        /// </summary>
        public Paladin(int id, string name) : base(id, name, health: 120, attackPower: 15, defencePower: 10)
        {
        }

        /// <summary>
        /// Paladin special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            Console.WriteLine($"{Name} uses Divine Strike on {target.Name}!");
            target.TakeDamage(AttackPower + 5);
        }
    }
}
