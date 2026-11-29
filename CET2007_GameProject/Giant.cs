using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Level 5 Giant enemy.
    /// </summary>
    internal class Giant : Character
    {
        public Giant(int id, string name = "Hill Giant") : base(id, name, health: 125, attackPower: 20, defencePower: 11)
        {
            Level = 5;
        }

        public override string Description => "Level 5 giant enemy using blunt stomps and piercing charges.";
        public override bool ShowExperience => false;
        public override string NormalDamageType => "blunt";
        public override string NormalAttackName => "Earthquake Stomp";
        public override string NormalAttackPrefix => $"{Name} triggers an ";
        public override string NormalAttackPreposition => " against";
        public override string SpecialDamageType => "pierce";
        public override string SpecialAttackName => "Reckless Charge";
        public override string SpecialAttackPrefix => $"{Name} channels a ";
        public override string SpecialAttackPreposition => " onto";
        public override double SpecialDamageMultiplier => 1.55;
    }
}