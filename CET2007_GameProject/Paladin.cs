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
        public override string NormalAttackPrefix => $"{Name} swings a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "radiant";
        public override string SpecialAttackName => "Divine Smite";
        public override string SpecialAttackPrefix => $"{Name} delivers a ";
        public override string SpecialAttackPreposition => " to";
        public override double SpecialDamageMultiplier => 1.5;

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
    }
}