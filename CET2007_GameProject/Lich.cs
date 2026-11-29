using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 5 Lich enemy.
    /// </summary>
    internal class Lich : Character
    {
        public Lich(int id, string name = "Undead Sorceror") : base(id, name, health: 120, attackPower: 19, defencePower: 10)
        {
            Level = 5;
        }

        public override string Description => "Level 5 spellcaster enemy combining necrotic and lightning attacks.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "necrotic";
        public override string NormalAttackName => "Ray of Sickness";
        public override string NormalAttackPrefix => $"{Name} casts a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "lightning";
        public override string SpecialAttackName => "Lightning Bolt";
        public override string SpecialAttackPrefix => $"{Name} calls down a ";
        public override string SpecialAttackPreposition => " on";
        public override double SpecialDamageMultiplier => 1.7;
    }
}