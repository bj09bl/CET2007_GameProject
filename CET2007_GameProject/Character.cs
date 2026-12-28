using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Represents a game character with core stats, handling damage calculation, abilities, progression, and formatting.
    /// </summary>
    public class Character : IHealable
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
        public bool ShowExperience { get; set; } = true;

        // Gets or sets a description of the character's role or abilities
        public string Description { get; set; } = string.Empty;

        // === Battle State & Cooldowns ===
        // Tracks remaining turns before the special ability can be used again (0 = ready)
        public int SpecialCooldownRemaining { get; private set; } = 0;

        // Helper so menus and battle checks stay readable
        public bool IsSpecialOnCooldown => SpecialCooldownRemaining > 0;

        // Returns true as long as Health is above 0
        public bool IsAlive => Health > 0;

        // Shared random generator for combat rolls (1-100)
        private static readonly Random rng = new Random();

        // Crit multiplier when an attack crits (e.g. 1.5x or 2.0x)
        public double CritMultiplier { get; set; } = 1.5;

        // Normal attack dice (default 2d10)
        public int NormalDiceCount { get; set; } = 2;
        public int NormalDiceSides { get; set; } = 10;

        // Special attack dice (default 4d8)
        public int SpecialDiceCount { get; set; } = 4;
        public int SpecialDiceSides { get; set; } = 8;

        // Optional flat bonus added directly to dice rolls (e.g. 4d4 + 4 -> NormalDiceBonus = 4)
        public int NormalDiceBonus { get; set; } = 0;
        public int SpecialDiceBonus { get; set; } = 0;

        // Stores the text of the last dice roll for display purposes
        public string LastDiceRollText { get; private set; } = string.Empty;

        // === Attack & Ability Metadata ===
        /// <summary>Gets or sets the name of the character's normal attack.</summary>
        public string NormalAttackName { get; set; } = "Normal Attack";
        public string NormalDamageType { get; set; } = "slash";
        public string NormalAttackPrefix { get; set; }
        public string NormalAttackPreposition { get; set; } = " at";

        /// <summary>Gets or sets the name of the character's unique special attack.</summary>
        public string SpecialAttackName { get; set; } = "Special Attack";
        public string SpecialDamageType { get; set; } = "slash";

        /// <summary>Gets or sets the damage multiplier for the character's unique special attack.</summary>
        public double SpecialDamageMultiplier { get; set; } = 1.0;
        public string SpecialAttackPrefix { get; set; }
        public string SpecialAttackPreposition { get; set; } = " on";

        /// <summary>Gets or sets the display name of this character's defensive action.</summary>
        public string DefendAbilityName { get; set; } = "Defend";
        public string DefendDamageType { get; set; } = "blunt";

        /// <summary>
        /// Gets or sets whether this character is currently bracing against the next incoming attack.
        /// </summary>
        public bool IsDefending { get; set; }

        // === Healing / IHealable Support ===
        // Controls whether this character can use healing actions in battle
        public bool CanHeal { get; set; } = false;
        public string HealAbilityName { get; set; } = "Heal";
        public string HealVerbPhrase { get; set; } = "heals for";
        public bool HealUsed { get; set; } = false;

        // === Constructor ===
        /// <summary>
        /// Initializes a new instance of the Character class with base stats and default attack text.
        /// </summary>
        public Character(int id, string name, int health, int attackPower, int defencePower)
        {
            Id = id;
            Name = name;
            Health = health;
            MaxHealth = health;
            AttackPower = attackPower;
            DefencePower = defencePower;
            NormalAttackPrefix = $"{name} attacks with ";
            SpecialAttackPrefix = $"{name} uses ";
        }

        // === Cooldown & Damage Methods ===
        // Resets at the start of a fight
        public void ResetSpecialAbility()
        {
            SpecialCooldownRemaining = 0;
        }

        public void TickSpecialCooldown()
        {
            if (SpecialCooldownRemaining > 0)
            {
                SpecialCooldownRemaining--;
            }
        }

        /// <summary>
        /// Applies final calculated damage to the character.
        /// </summary>
        public void TakeDamage(int damage)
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
        /// Executes a healing ability once per battle if the character can heal.
        /// </summary>
        public void Heal(int amount)
        {
            if (!CanHeal)
            {
                Console.WriteLine($"{Name} cannot use healing abilities.");
                return;
            }

            if (HealUsed)
            {
                Console.WriteLine($"{Name} has already used {HealAbilityName} this battle!");
                return;
            }

            HealUsed = true;
            UseHealAbility(HealAbilityName, amount);
        }

        /// <summary>
        /// Applies clamped healing to the character and prints the healing message.
        /// </summary>
        public void UseHealAbility(string abilityName, int amount)
        {
            int actualHeal = Math.Min(amount, MaxHealth - Health);
            Health += actualHeal;
            Console.WriteLine($"{Name} uses {abilityName} and {HealVerbPhrase} {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
        }

        /// <summary>
        /// Resets once-per-battle healing usage between fights.
        /// </summary>
        public void ResetHeal()
        {
            HealUsed = false;
        }

        // === Combat Actions ===
        /// <summary>Calculates normal attack damage against a target before performing the attack.</summary>
        public int CalculateNormalDamage(Character target)
        {
            int rolledDice = RollDice(NormalDiceCount, NormalDiceSides) + NormalDiceBonus;
            int statBonus = AttackPower / 4;
            int rawDamage = rolledDice + statBonus;
            int damage = rawDamage - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>Executes a normal attack against a target character.</summary>
        public void UseNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            string prefix = string.IsNullOrEmpty(NormalAttackPrefix) ? $"{Name} attacks with " : NormalAttackPrefix;
            ExecuteAttack(prefix, NormalAttackName, NormalAttackPreposition, target, normalDamage, NormalDamageType, NormalDiceCount, NormalDiceSides);
        }

        /// <summary>Calculates special ability damage against a target before casting.</summary>
        public int CalculateSpecialDamage(Character target)
        {
            int rolledDice = RollDice(SpecialDiceCount, SpecialDiceSides) + SpecialDiceBonus;
            int statBonus = AttackPower / 4;
            int rawDamage = rolledDice + statBonus;
            int damage = rawDamage - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>
        /// Executes a special attack against a target character.
        /// </summary>
        public void UseSpecialAttack(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAttackName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int specialDamage = CalculateSpecialDamage(target);
            string prefix = string.IsNullOrEmpty(SpecialAttackPrefix) ? $"{Name} uses " : SpecialAttackPrefix;
            ExecuteAttack(prefix, SpecialAttackName, SpecialAttackPreposition, target, specialDamage, SpecialDamageType, SpecialDiceCount, SpecialDiceSides);
        }

        /// <summary>
        /// Rolls for a 10% miss chance or 10% critical hit and returns the adjusted damage.
        /// Sets isMiss and isCrit flags so the attack message can report the outcome clearly.
        /// </summary>
        public bool LastAttackMissed { get; private set; }
        public bool LastAttackCrit { get; private set; }
        public int LastAttackRolledDamage { get; private set; }

        private int CalculateHitChance(int baseDamage, int extraCritDiceCount, int extraCritDiceSides)
        {
            int roll = rng.Next(1, 101);
            LastAttackMissed = false;
            LastAttackCrit = false;

            if (roll <= 7) // ~7% miss chance
            {
                LastAttackMissed = true;
                return 0;
            }

            if (roll >= 94) // ~7% crit chance
            {
                LastAttackCrit = true;
                int extraDice = RollDice(extraCritDiceCount, extraCritDiceSides);
                int critDamage = baseDamage + extraDice;
                return critDamage < 1 ? 1 : critDamage;
            }

            return baseDamage < 1 ? 1 : baseDamage;
        }

        /// <summary>
        /// Rolls a set of dice (e.g. 2d10 -> diceCount = 2, diceSides = 10) and returns the total.
        /// </summary>
        public int RollDice(int diceCount, int diceSides)
        {
            if (diceCount < 1 || diceSides < 1)
            {
                LastDiceRollText = "";
                return 0;
            }

            int total = 0;
            List<int> rolls = new List<int>();

            for (int i = 0; i < diceCount; i++)
            {
                int roll = rng.Next(1, diceSides + 1);
                rolls.Add(roll);
                total += roll;
            }

            LastDiceRollText = "[" + string.Join(", ", rolls) + "]";
            return total;
        }

        // === Progression Methods ===
        /// <summary>
        /// Adds experience points and triggers level-ups whenever the xp threshold is met.
        /// </summary>
        public void GainExperience(int amount)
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
        public void LevelUp()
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
        public string GetRosterDetails()
        {
            string xpText = ShowExperience ? $" | XP: {Experience,3}/{ExperienceToNextLevel,-3}" : "";
            string details = $"ID: {Id,-3} | Lv.{Level,-2} | {Name,-17}{xpText} | HP: {Health}/{MaxHealth,-4} | Atk: {AttackPower,-3} | Def: {DefencePower,-3} | Normal: {NormalAttackName,-14} | Special: {SpecialAttackName} (1/battle)";

            if (CanHeal)
            {
                details += $" | Heal: {HealAbilityName}";
            }

            return details;
        }

        public void DisplayDetails()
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

            if (CanHeal)
            {
                string healStatus = HealUsed ? "Used" : "Available";
                Console.WriteLine($" Heal Ability:   {HealAbilityName} ({healStatus})");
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
                case "lightning":
                    return ConsoleColor.Blue;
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
                default:
                    return ConsoleColor.Gray;
            }
        }

        /// <summary>
        /// Prints a color-highlighted attack message and applies damage to the target.
        /// Rolls hit/crit/miss outcome, prints a color-highlighted attack message, and applies damage if it hits.
        /// </summary>
        public void ExecuteAttack(
            string prefixText,
            string abilityName,
            string prepositionText,
            Character target,
            int damage,
            string damageType,
            int critDiceCount = 2,
            int critDiceSides = 10)
        {
            int rolledDamage = CalculateHitChance(damage, critDiceCount, critDiceSides);
            LastAttackRolledDamage = rolledDamage;
            ConsoleColor color = GetDamageColor(damageType);

            if (LastAttackMissed)
            {
                Console.Write(prefixText);
                WriteColored(abilityName, color);
                Console.WriteLine($"{prepositionText} {target.Name}, but it MISSED! (0 damage)");
                return;
            }

            // Print the dice roll breakdown before the attack summary line
            if (!string.IsNullOrEmpty(LastDiceRollText))
            {
                Console.WriteLine($"Dice roll: {LastDiceRollText}");
            }

            string critTag = LastAttackCrit ? " CRITICAL HIT!" : "";

            Console.Write(prefixText);
            WriteColored(abilityName, color);
            Console.Write($"{prepositionText} {target.Name} for ");
            WriteColored($"{rolledDamage} {damageType} damage", color);
            Console.WriteLine($"!{critTag}");

            target.TakeDamage(rolledDamage);
        }
    }
}