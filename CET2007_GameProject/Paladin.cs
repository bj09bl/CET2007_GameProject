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
        public Paladin(int id, string name) : base(id, name, health: 120, attackPower: 12, defencePower: 12)
        {
        }

        public void Heal(int amount)
        {
            int actualHeal = amount;
            if (Health + actualHeal > MaxHealth)
            {
                actualHeal = MaxHealth - Health;
            }

            Health += actualHeal;
            Console.WriteLine($"{Name} channels holy light and heals for {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
        }

        public override string NormalAttackName => "Sword Slash";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = AttackPower - target.DefencePower;
            if (normalDamage < 1) normalDamage = 1;

            target.TakeDamage(AttackPower);
            Console.WriteLine($"{Name} swings their sword at {target.Name} for {normalDamage} damage!");
        }

        /// <summary>
        /// Paladin special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            int specialDamage = (AttackPower + 10) - target.DefencePower;
            if (specialDamage < 1) specialDamage = 1;

            target.TakeDamage(AttackPower + 10);
            Console.WriteLine($"{Name} delivers a Divine Smite to {target.Name} for {specialDamage} damage!");
        }
        public override string SpecialAbilityName => "Divine Smite";
    }
}