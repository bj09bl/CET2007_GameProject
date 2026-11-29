using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 1 Goblin enemy.
    /// </summary>
    internal class Goblin : Character
    {
        public Goblin(int id, string name = "Goblin Scout") : base(id, name, health: 55, attackPower: 14, defencePower: 5)
        {
            Level = 1;
        }

        public override string Description => "Level 1 starter enemy with low defense and moderate attack power.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "slash";
        public override string NormalAttackName => "Frenzied Attack";
        public override string NormalAttackPrefix => $"{Name} unleashes a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "poison";
        public override string SpecialAttackName => "Acid Arrow";
        public override string SpecialAttackPrefix => $"{Name} executes a ";
        public override string SpecialAttackPreposition => " on";
        public override double SpecialDamageMultiplier => 1.45;
    }
}