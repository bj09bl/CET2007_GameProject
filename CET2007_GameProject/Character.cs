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
        // === Core Identity & Stats ===
        public int Id { get; private set; }
        public string Name { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int AttackPower { get; set; }
        public int DefencePower { get; set; }

        // Gets or sets the character's current level
        public int Level { get; set; } = 1;

        // Gets or sets the character's current experience points toward the next level
        public int Experience { get; set; } = 0;

        // Gets or sets the experience points required to reach the next level
        public int ExperienceToNextLevel { get; set; } = 75;

        // Controls whether XP progress is shown when formatting this character
        public virtual bool ShowExperience => true;

        // Gets a description of the character's role or abilities, to be overridden by subclasses
        public virtual string Description => string.Empty;

        // === Battle State & Cooldowns ===
        // Tracks remaining turns before the special ability can be used again (0 = ready)
        public int SpecialCooldownRemaining { get; private set; } = 0;

        // Helper so menus and battle checks stay readable
        public bool IsSpecialOnCooldown => SpecialCooldownRemaining > 0;

        // returns true as long as Health is above 0
        public bool IsAlive => Health > 0;

        // === Attack & Ability Metadata ===
        /// <summary>Gets the name of the character's normal attack.</summary>
        public virtual string NormalAttackName => "Normal Attack";
        public virtual string NormalDamageType => "slash";
        public virtual string NormalAttackPrefix => $"{Name} attacks with ";
        public virtual string NormalAttackPreposition => " at";

        /// <summary>Gets the name of the character's unique special attack.</summary>
        public virtual string SpecialAttackName => "Special Attack";
        public virtual string SpecialDamageType => "slash";

        /// <summary>Gets the damage multiplier for the character's unique special attack.</summary>
        public virtual double SpecialDamageMultiplier => 1.0;
        public virtual string SpecialAttackPrefix => $"{Name} uses ";
        public virtual string SpecialAttackPreposition => " on";

        /// <summary>Gets the verb phrase used when healing.</summary>
        public virtual string HealVerbPhrase => "heals for";

        /// <summary>
        /// Gets the display name of this character's defensive action.
        /// </summary>
        public virtual string DefendAbilityName => "Defend";

        /// <summary>
        /// Gets or sets whether this character is currently bracing against the next incoming attack.
        /// </summary>
        public bool IsDefending { get; set; }

        // === Constructor ===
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

        // === Cooldown & Damage Methods ===
        // Resets at the start of a fight
        public virtual void ResetSpecialAbility()
        {
            SpecialCooldownRemaining = 0;
        }

        public virtual void TickSpecialCooldown()
        {
            if (SpecialCooldownRemaining > 0)
            {
                SpecialCooldownRemaining--;
            }
        }

        /// <summary>
        /// Applies final calculated damage to the character.
        /// </summary>
        public virtual void TakeDamage(int damage)
        {
            if (damage < 1) damage = 1; // Minimum 1 damage

            if (IsDefending)
            {
                // 75% damage reduction -> 25% damage taken (minimum 1)
                damage = Math.Max(1, (int)Math.Round(damage * 0.25));
                IsDefending = false;
            }

            Health -= damage;
            if (Health < 0) Health = 0;
        }

        /// <summary>
        /// Applies clamped healing to the character and prints the healing message.
        /// </summary>
        protected void UseHealAbility(string abilityName, int amount)
        {
            int actualHeal = Math.Min(amount, MaxHealth - Health);
            Health += actualHeal;
            Console.WriteLine($"{Name} uses {abilityName} and {HealVerbPhrase} {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
        }

        // === Combat Actions ===
        /// <summary>Calculates normal attack damage against a target before performing the attack.</summary>
        public virtual int CalculateNormalDamage(Character target)
        {
            int damage = AttackPower - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>Executes a normal attack against a target character.</summary>
        public virtual void UseNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            ApplyColorToAttack(NormalAttackPrefix, NormalAttackName, NormalAttackPreposition, target, normalDamage, NormalDamageType);
        }

        /// <summary>Calculates special ability damage against a target before casting.</summary>
        public virtual int CalculateSpecialDamage(Character target)
        {
            int rawDamage = (int)Math.Round(AttackPower * SpecialDamageMultiplier);
            int damage = rawDamage - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>
        /// Executes a special attack against a target character.
        /// </summary>
        public virtual void UseSpecialAttack(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAttackName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int specialDamage = CalculateSpecialDamage(target);
            ApplyColorToAttack(SpecialAttackPrefix, SpecialAttackName, SpecialAttackPreposition, target, specialDamage, SpecialDamageType);
        }

        // === Progression Methods ===
        /// <summary>
        /// Adds experience points and triggers level-ups whenever the xp threshold is met.
        /// </summary>
        public virtual void GainExperience(int amount)
        {
            if (amount <= 0) return;

            Experience += amount;
            Console.WriteLine($"{Name} gained {amount} XP! ({Experience}/{ExperienceToNextLevel} XP)");

            while (Experience >= ExperienceToNextLevel)
            {
                Experience -= ExperienceToNextLevel;
                LevelUp();
            }
        }

        /// <summary>
        /// Increases the character's level, permanently boosts stats, restores health, and raises the next XP threshold.
        /// </summary>
        public virtual void LevelUp()
        {
            Level++;
            MaxHealth += 10;
            Health = MaxHealth;
            AttackPower += 2;
            DefencePower += 1;
            ExperienceToNextLevel += 10;

            Console.WriteLine($"*** {Name} reached Level {Level}! (+10 Max HP, +2 ATK, +1 DEF) ***");
        }

        // === Display & Formatting Methods ===
        /// <summary>
        /// Returns a formatted string of the character's current stats.
        /// </summary>
        public override string ToString()
        {
            string title = $"Lv.{Level} {Name}";
            string hpText = $"HP: {Health,3}/{MaxHealth,-3}";
            string atkText = $"Atk: {AttackPower,2}";
            string defText = $"Def: {DefencePower,2}";
            string xpText = ShowExperience ? $" | XP: {Experience,3}/{ExperienceToNextLevel,-3}" : "";

            return $"{title,-24} | {hpText} | {atkText} | {defText}{xpText}";
        }

        /// <summary>
        /// Returns detailed roster information including level, XP, stats, and abilities.
        /// </summary>
        public virtual string GetRosterDetails()
        {
            string xpText = ShowExperience ? $" | XP: {Experience,3}/{ExperienceToNextLevel,-3}" : "";
            string details = $"ID: {Id,-3} | Lv.{Level,-2} | {Name,-17}{xpText} | HP: {Health}/{MaxHealth,-4} | Atk: {AttackPower,-3} | Def: {DefencePower,-3} | Normal: {NormalAttackName,-14} | Special: {SpecialAttackName} (1/battle)";

            if (this is IHealable healer)
            {
                details += $" | Heal: {healer.HealAbilityName}";
            }

            return details;
        }

        public virtual void DisplayDetails()
        {
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($" {Name}  |  ID: {Id}  |  Level {Level}");
            Console.WriteLine("--------------------------------------------------");

            if (Description != "")
            {
                Console.WriteLine($" {Description}");
                Console.WriteLine("--------------------------------------------------");
            }

            Console.WriteLine($" HP:  {Health,3}/{MaxHealth,-3}   ATK: {AttackPower,2}   DEF: {DefencePower,2}");
            if (ShowExperience)
            {
                Console.WriteLine($" XP:  {Experience,3}/{ExperienceToNextLevel,-3}");
            }

            Console.WriteLine($" Normal Attack:  {NormalAttackName} ({NormalDamageType})");
            Console.WriteLine($" Special Attack: {SpecialAttackName} ({SpecialDamageType}, {SpecialDamageMultiplier}x DMG, 3-turn CD)");

            if (this is IHealable healable)
            {
                string healStatus = healable.HealUsed ? "Used" : "Available";
                Console.WriteLine($" Heal Ability:   {healable.HealAbilityName} ({healStatus})");
            }

            Console.WriteLine("--------------------------------------------------");
        }

        // === Console Color Helpers ===
        /// <summary>
        /// Writes text to the console using the specified foreground color.
        /// </summary>
        public static void WriteColored(string text, ConsoleColor color)
        {
            ConsoleColor oldColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ForegroundColor = oldColor;
        }

        /// <summary>
        /// Returns the console color associated with a given damage type.
        /// </summary>
        public static ConsoleColor GetDamageColor(string damageType)
        {
            switch (damageType.ToLower())
            {
                case "fire":
                    return ConsoleColor.DarkYellow;
                case "ice":
                    return ConsoleColor.Cyan;
                case "slash":
                    return ConsoleColor.White;
                case "pierce":
                    return ConsoleColor.DarkRed;
                case "blunt":
                    return ConsoleColor.DarkGray;
                case "necrotic":
                    return ConsoleColor.DarkGreen;
                case "radiant":
                    return ConsoleColor.Yellow;
                case "poison":
                    return ConsoleColor.Green;
                case "force":
                    return ConsoleColor.Magenta;
                case "lightning":
                    return ConsoleColor.Blue;
                default:
                    return ConsoleColor.Gray;
            }
        }

        /// <summary>
        /// Prints a color-highlighted attack message and applies damage to the target.
        /// </summary>
        public void ApplyColorToAttack(
            string prefixText,
            string abilityName,
            string prepositionText,
            Character target,
            int damage,
            string damageType)
        {
            ConsoleColor color = GetDamageColor(damageType);

            Console.Write(prefixText);
            WriteColored(abilityName, color);
            Console.Write($"{prepositionText} {target.Name} for ");
            WriteColored($"{damage} {damageType} damage", color);
            Console.WriteLine("!");

            target.TakeDamage(damage);
        }
    }
}