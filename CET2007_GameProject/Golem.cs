using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 3 Golem enemy.
    /// </summary>
    internal class Golem : Character
    {
        public Golem(int id, string name = "Ice Golem") : base(id, name, health: 95, attackPower: 18, defencePower: 9)
        {
            Level = 3;
        }

        public override string Description => "Level 3 construct enemy wielding frost and ice attacks.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "ice";
        public override string NormalAttackName => "Frost Fist";
        public override string NormalAttackPrefix => $"{Name} slams a ";
        public override string NormalAttackPreposition => " into";
        public override string SpecialDamageType => "ice";
        public override string SpecialAttackName => "Ice Storm";
        public override string SpecialAttackPrefix => $"{Name} summons an ";
        public override string SpecialAttackPreposition => " over";
        public override double SpecialDamageMultiplier => 1.5;
    }
}