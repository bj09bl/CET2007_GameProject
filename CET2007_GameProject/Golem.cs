using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 3 construct enemy wielding frost and ice attacks.
    /// </summary>
    internal class Golem : Character
    {
        public Golem(int id, string name = "Ice Golem") : base(id, name, health: 95, attackPower: 18, defencePower: 9)
        {
            Level = 3;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "ice";
        public override string NormalAttackName => "Frost Fist";
        public override string SpecialDamageType => "ice";
        public override string SpecialAttackName => "Ice Storm";
        public override double SpecialDamageMultiplier => 1.5;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} slams a ", NormalAttackName, " into", target, damage, NormalDamageType);
        }

        public override void UseSpecialAttack(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAttackName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int damage = CalculateSpecialDamage(target);
            ApplyColorToAttack($"{Name} summons an ", SpecialAttackName, " over", target, damage, SpecialDamageType);
        }
    }
}