using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 1 Wolf enemy.
    /// </summary>
    internal class Wolf : Character
    {
        public Wolf(int id, string name = "Scrawny Wolf") : base(id, name, health: 50, attackPower: 13, defencePower: 4)
        {
            Level = 1;
        }

        public override string Description => "Level 1 beast enemy with agile claw and bite attacks.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "slash";
        public override string NormalAttackName => "Savage Attack";
        public override string NormalAttackPrefix => $"{Name} lunges with a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "necrotic";
        public override string SpecialAttackName => "Feral Bite";
        public override string SpecialAttackPrefix => $"{Name} sinks in a ";
        public override string SpecialAttackPreposition => " on";
        public override double SpecialDamageMultiplier => 1.4;
    }
}