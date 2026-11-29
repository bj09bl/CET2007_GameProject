using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 1 Spider enemy.
    /// </summary>
    internal class Spider : Character
    {
        public Spider(int id, string name = "Cave Spider") : base(id, name, health: 60, attackPower: 15, defencePower: 6)
        {
            Level = 1;
        }
        
        public override string Description => "Level 1 venomous arachnid enemy with poison-based attacks.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "poison";
        public override string NormalAttackName => "Venomous Bite";
        public override string NormalAttackPrefix => $"{Name} strikes with a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "poison";
        public override string SpecialAttackName => "Poison Spit";
        public override string SpecialAttackPrefix => $"{Name} launches ";
        public override string SpecialAttackPreposition => " at";
        public override double SpecialDamageMultiplier => 1.5;
    }
}