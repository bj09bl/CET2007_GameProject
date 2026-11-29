using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 3 Skeleton enemy.
    /// </summary>
    internal class Skeleton : Character
    {
        public Skeleton(int id, string name = "Skeleton Warrior") : base(id, name, health: 85, attackPower: 16, defencePower: 7)
        {
            Level = 3;
        }

        public override string Description => "Level 3 mid-tier enemy with tougher armor and stronger attacks than the Goblin.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "slash";
        public override string NormalAttackName => "Bone Slash";
        public override string NormalAttackPrefix => $"{Name} slashes with a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "necrotic";
        public override string SpecialAttackName => "Shadow Strike";
        public override string SpecialAttackPrefix => $"{Name} unleashes a ";
        public override string SpecialAttackPreposition => " on";
        public override double SpecialDamageMultiplier => 1.4;
    }
}