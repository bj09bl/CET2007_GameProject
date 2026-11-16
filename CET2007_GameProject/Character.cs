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

        /// <summary>
        /// Applies incoming damage to the character, calculating damage based on defense power.
        /// </summary>
        public virtual void TakeDamage(int amount)
        {
            int damageTaken = amount - DefencePower;
            if (damageTaken < 1) damageTaken = 1; // Minimum 1 damage
            Health -= damageTaken;
            if (Health < 0) Health = 0;
        }

        /// <summary>Gets the name of the character's normal attack.</summary>
        public virtual string NormalAttackName => "Normal Attack";

        /// <summary>Executes a normal attack against a target character.</summary>
        public virtual void PerformNormalAttack(Character target)
        {
            int normalDamage = AttackPower - target.DefencePower;
            if (normalDamage < 1) normalDamage = 1;

            target.TakeDamage(AttackPower);
            Console.WriteLine($"{Name} attacks {target.Name} for {normalDamage} damage.");
        }

        /// <summary>
        /// Executes a special ability against a target character.
        /// </summary>
        public virtual void UseSpecialAbility(Character target)
        {
            Console.WriteLine($"{Name} uses a special ability on {target.Name}!");
            target.TakeDamage(AttackPower);
        }

        /// <summary>Gets the name of the character's unique special ability.</summary>
        public virtual string SpecialAbilityName => "Special Ability";

        /// <summary>Calculates the raw damage dealt by the special ability against a target's defense.</summary>
        public virtual int CalculateSpecialDamage(Character target)
        {
            int damage = AttackPower - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>
        /// Returns a formatted string of the character's current stats.
        /// </summary>
        public override string ToString()
        {
            return $"{Name} | HP: {Health} | Atk: {AttackPower} | Def: {DefencePower}";
        }
    }
}
