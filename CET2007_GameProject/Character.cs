using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Represents a base game character with core stats, handling damage calculation and special abilities.
    /// </summary>
    internal class Character
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int AttackPower { get; set; }
        public int DefencePower { get; set; }

        // Tracks whether the special ability has been used in the current battle
        public bool SpecialAbilityUsed { get; set; } = false;

        // returns true as long as Health is above 0
        public bool IsAlive => Health > 0;

        /// <summary>
        /// Initializes a new instance of the Character class with placeholder stats.
        /// </summary>
        public Character(int id, string name, int health, int attackPower, int defencePower)
        {
            Id = id;
            Name = name;
            Health = health;
            MaxHealth = health;
            AttackPower = attackPower;
            DefencePower = defencePower;
        }

        // Resets at the start of a fight
        public virtual void ResetSpecialAbility()
        {
            SpecialAbilityUsed = false;
        }

        /// <summary>
        /// Applies final calculated damage to the character.
        /// </summary>
        public virtual void TakeDamage(int damage)
        {
            if (damage < 1) damage = 1; // Minimum 1 damage
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        /// <summary>Gets the name of the character's normal attack.</summary>
        public virtual string NormalAttackName => "Normal Attack";

        /// <summary>Calculates normal attack damage against a target before performing the attack.</summary>
        public virtual int CalculateNormalDamage(Character target)
        {
            int damage = AttackPower - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>Executes a normal attack against a target character.</summary>
        public virtual void PerformNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            Console.WriteLine($"{Name} attacks {target.Name} for {normalDamage} damage.");
            target.TakeDamage(normalDamage);
        }

        /// <summary>Gets the name of the character's unique special ability.</summary>
        public virtual string SpecialAbilityName => "Special Ability";

        /// <summary>Calculates special ability damage against a target before casting.</summary>
        public virtual int CalculateSpecialDamage(Character target)
        {
            int damage = AttackPower - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>
        /// Executes a special ability against a target character.
        /// </summary>
        public virtual void UseSpecialAbility(Character target)
        {
            if (SpecialAbilityUsed)
            {
                Console.WriteLine($"{Name} has already used {SpecialAbilityName} this battle!");
                return;
            }

            SpecialAbilityUsed = true;
            int specialDamage = CalculateSpecialDamage(target);
            Console.WriteLine($"{Name} uses {SpecialAbilityName} on {target.Name} for {specialDamage} damage!");
            target.TakeDamage(specialDamage);
        }

        /// <summary>
        /// Returns a formatted string of the character's current stats.
        /// </summary>
        public override string ToString()
        {
            return $"{Name} | HP: {Health} | Atk: {AttackPower} | Def: {DefencePower}";
        }

        public virtual string GetRosterDetails()
        {
            string details = $"ID: {Id,-3} | {Name,-17} | HP: {Health}/{MaxHealth,-4} | Atk: {AttackPower,-3} | Def: {DefencePower,-3} | Normal: {NormalAttackName,-14} | Special: {SpecialAbilityName} (1/battle)";

            if (this is IHealable healer)
            {
                details += $" | Heal: {healer.HealAbilityName}";
            }

            return details;
        }
    }
}
