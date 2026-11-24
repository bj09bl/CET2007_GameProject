using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Paladin character with high defense and health.
    /// </summary>
    internal class Paladin : Character, IHealable
    {
        /// <summary>
        /// Initializes a new instance of the Paladin class with unique stats.
        /// </summary>
        public Paladin(int id, string name) : base(id, name, health: 60, attackPower: 13, defencePower: 8)
        {
        }

        public string HealAbilityName => "Bandage Wounds";
        public bool HealUsed { get; set; } = false;
        public override string NormalDamageType => "slash";
        public override string NormalAttackName => "Sword Slash";
        public override string SpecialDamageType => "radiant";
        public override string SpecialAbilityName => "Divine Smite";

        public void ResetHeal()
        {
            HealUsed = false;
        }

        public void Heal(int amount)
        {
            if (HealUsed)
            {
                Console.WriteLine($"{Name} has already used {HealAbilityName} this battle!");
                return;
            }

            HealUsed = true;
            int actualHeal = Math.Min(amount, MaxHealth - Health);
            Health += actualHeal;
            Console.WriteLine($"{Name} uses {HealAbilityName} and heals for {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
        }

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} swings a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int specialDamage = (int)Math.Round(AttackPower * 1.5);
            int damage = specialDamage - target.DefencePower;

            if (damage < 1)
            {
                return 1;
            }
            else
            {
                return damage;
            }
        }

        /// <summary>
        /// Paladin special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAbilityName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int damage = CalculateSpecialDamage(target);
            ExecuteColoredAttack($"{Name} delivers a ", SpecialAbilityName, " to", target, damage, SpecialDamageType);
        }
    }
}