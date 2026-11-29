using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 7 Dragon boss enemy.
    /// </summary>
    internal class Dragon : Character
    {
        public Dragon(int id, string name = "Ancient Dragon") : base(id, name, health: 180, attackPower: 23, defencePower: 14)
        {
            Level = 7;
        }

        public override string Description => "Level 7 boss enemy with high stats, blunt tail attacks, and fire breath.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "pierce";
        public override string NormalAttackName => "Jagged Bite";
        public override string NormalAttackPrefix => $"{Name} lashes out with a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "fire";
        public override string SpecialAttackName => "Dragon Breath";
        public override string SpecialAttackPrefix => $"{Name} unleashes its ";
        public override string SpecialAttackPreposition => " aimed at";
        public override double SpecialDamageMultiplier => 1.7;
    }
}