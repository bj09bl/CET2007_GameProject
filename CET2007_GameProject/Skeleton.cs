using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 3 mid-tier enemy with tougher armor and stronger attacks than the Goblin.
    /// </summary>
    internal class Skeleton : Character
    {
        public Skeleton(int id, string name = "Skeleton Warrior") : base(id, name, health: 85, attackPower: 16, defencePower: 7)
        {
            Level = 3;
        }

        public override bool ShowExperience => false;
        public override string NormalDamageType => "slash";
        public override string NormalAttackName => "Bone Slash";
        public override string SpecialDamageType => "necrotic";
        public override string SpecialAttackName => "Shadow Strike";
        public override double SpecialDamageMultiplier => 1.4;

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} slashes with a ", NormalAttackName, " at", target, damage, NormalDamageType);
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
            ApplyColorToAttack($"{Name} unleashes a ", SpecialAttackName, " on", target, damage, SpecialDamageType);
        }
    }
}