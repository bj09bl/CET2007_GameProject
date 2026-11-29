using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 5 Demon enemy.
    /// </summary>
    internal class Demon : Character
    {
        public Demon(int id, string name = "Demon Knight") : base(id, name, health: 130, attackPower: 21, defencePower: 12)
        {
            Level = 5;
        }

        public override string Description => "Level 5 fiendish knight wielding fire and radiant abilities.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "fire";
        public override string NormalAttackName => "Flame Blade";
        public override string NormalAttackPrefix => $"{Name} swings a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "radiant";
        public override string SpecialAttackName => "Sun Beam";
        public override string SpecialAttackPrefix => $"{Name} channels a ";
        public override string SpecialAttackPreposition => " onto";
        public override double SpecialDamageMultiplier => 1.65;
    }
}