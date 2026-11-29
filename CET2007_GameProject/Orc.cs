using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 3 Orc enemy.
    /// </summary>
    internal class Orc : Character
    {
        public Orc(int id, string name = "Orc Brute") : base(id, name, health: 90, attackPower: 17, defencePower: 8)
        {
            Level = 3;
        }

        public override string Description => "Level 3 heavy blunt bruiser with crushing melee strikes.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "blunt";
        public override string NormalAttackName => "Club Smash";
        public override string NormalAttackPrefix => $"{Name} swings a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "blunt";
        public override string SpecialAttackName => "Crushing Blow";
        public override string SpecialAttackPrefix => $"{Name} delivers a ";
        public override string SpecialAttackPreposition => " to";
        public override double SpecialDamageMultiplier => 1.45;
    }
}