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
        public override string NormalAttackPrefix => $"{Name} strikes with a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "poison";
        public override string SpecialAttackName => "Sneak attack";
        public override string SpecialAttackPrefix => $"{Name} executes a ";
        public override string SpecialAttackPreposition => " on";
        public override double SpecialDamageMultiplier => 1.65;
    }
}