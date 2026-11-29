using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Rogue hero focused on being a compromise between paladin and wizard with moderate stats.
    /// </summary>
    internal class Rogue : Character
    {
        public Rogue(int id, string name) : base(id, name, health: 55, attackPower: 15, defencePower: 6)
        {
        }

        public override string Description => "A Rogue character with high attack power and low defence power.";
        public override string DefendAbilityName => "Parry";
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