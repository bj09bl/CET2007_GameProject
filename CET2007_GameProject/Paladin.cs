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
        public Paladin(int id, string name) : base(id, name, health: 65, attackPower: 13, defencePower: 9)
        {
        }

        public string HealAbilityName => "Bandage Wounds";

        public void Heal(int amount)
        {
            int actualHeal = amount;
            if (Health + actualHeal > MaxHealth)
            {
                actualHeal = MaxHealth - Health;
            }

            Health += actualHeal;
            Console.WriteLine($"{Name} uses {HealAbilityName} and heals for {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
        }

        public override string NormalDamageType => "slash";
        public override string NormalAttackName => "Sword Slash";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            ConsoleColor normalColor = GetDamageColor(NormalDamageType);

            Console.Write($"{Name} swings a ");
            WriteColored(NormalAttackName, normalColor);
            Console.Write($" at {target.Name} for ");
            WriteColored($"{normalDamage} {NormalDamageType} damage", normalColor);
            Console.WriteLine("!");
            target.TakeDamage(normalDamage);
        }

        public override string SpecialDamageType => "radiant";
        public override string SpecialAbilityName => "Divine Smite";

        public override int CalculateSpecialDamage(Character target)
        {
            int damage = (AttackPower + 10) - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>
        /// Paladin special ability: attacks the target and deals additional damage.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            if (SpecialAbilityUsed)
            {
                Console.WriteLine($"{Name} has already used {SpecialAbilityName} this battle!");
                return;
            }

            SpecialAbilityUsed = true;
            int specialDamage = CalculateSpecialDamage(target);
            ConsoleColor specialColor = GetDamageColor(SpecialDamageType);

            Console.Write($"{Name} delivers a ");
            WriteColored(SpecialAbilityName, specialColor);
            Console.Write($" to {target.Name} for ");
            WriteColored($"{specialDamage} {SpecialDamageType} damage", specialColor);
            Console.WriteLine("!");
            target.TakeDamage(specialDamage);
        }
    }
}