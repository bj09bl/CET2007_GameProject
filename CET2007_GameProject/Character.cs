using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Represents a game character with core stats, handling damage calculation, abilities, progression, gear, and formatting.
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

        // === Currency & Gear ===
        public int Gold { get; set; } = 0;
        public List<GearItem> OwnedGear { get; set; } = new List<GearItem>();
        public GearItem EquippedNecklace { get; private set; }
        public GearItem EquippedBracelet { get; private set; }
        public GearItem EquippedRing { get; private set; }

        // Gets or sets the character's current level
        public int Level { get; set; } = 1;

        // Gets or sets the character's current experience points toward the next level
        public int Experience { get; set; } = 0;

        // Gets or sets the experience points required to reach the next level
        public int ExperienceToNextLevel { get; set; } = 75;

        // Controls how much max health increases per level-up (default 5)
        private const int HealthIncrement = 5;

        // Controls how much the XP threshold increases per level-up (default 10)
        private const int XpThresholdIncrement = 10;

        // Controls whether XP progress is shown when formatting this character
        public bool ShowExperience { get; set; } = true;

        // Gets or sets a description of the character's role or abilities
        public string Description { get; set; } = string.Empty;

        // === Battle State & Cooldowns ===
        // Cooldown length in turns when the special ability is used (defaults to 3)
        public int SpecialCooldownDuration { get; set; } = 3;

        // Tracks remaining turns before the special ability can be used again (0 = ready)
        public int SpecialCooldownRemaining { get; private set; } = 0;

        // Helper so menus and battle checks stay readable
        public bool IsSpecialOnCooldown => SpecialCooldownRemaining > 0;

        // Cooldown length in turns for the defensive action (0 = no cooldown)
        public int DefendCooldownDuration { get; set; } = 0;

        // Tracks remaining turns before the defensive action can be used again (0 = ready)
        public int DefendCooldownRemaining { get; private set; } = 0;

        // Helper so menus and battle checks stay readable
        public bool IsDefendOnCooldown => DefendCooldownRemaining > 0;

        // Tracks outcome of the most recent defended hit ("SUCCESS", "FAIL", or empty)
        public string LastDefendOutcome { get; private set; } = string.Empty;

        // Returns true as long as Health is above 0
        public bool IsAlive => Health > 0;

        // Shared random generator for combat rolls (1-100)
        private static readonly Random rng = new Random();

        // Normal attack dice (default 2d10)
        public int NormalDiceCount { get; set; } = 2;
        public int NormalDiceSides { get; set; } = 10;

        // Special attack dice (default 4d8)
        public int SpecialDiceCount { get; set; } = 4;
        public int SpecialDiceSides { get; set; } = 8;

        // Optional flat bonus added directly to dice rolls (e.g. 4d4 + 4 -> NormalDiceBonus = 4)
        public int NormalDiceBonus { get; set; } = 0;
        public int SpecialDiceBonus { get; set; } = 0;

        // === Attack & Ability Metadata ===
        /// <summary>Gets or sets the name of the character's normal attack.</summary>
        public string NormalAttackName { get; set; } = "Normal Attack";
        public string NormalDamageType { get; set; } = "slash";

        /// <summary>Gets or sets the name of the character's unique special attack.</summary>
        public string SpecialAttackName { get; set; } = "Special Attack";
        public string SpecialDamageType { get; set; } = "slash";

        /// <summary>Gets or sets the display name of this character's defensive action.</summary>
        public string DefendAbilityName { get; set; } = "Defend";
        public string DefendDamageType { get; set; } = "blunt";

        /// <summary>
        /// Gets or sets whether this character is currently bracing against the next incoming attack.
        /// </summary>
        public bool IsDefending { get; set; }

        // Action verb used in battle messages (e.g., "uses", "casts")
        public string NormalActionVerb { get; set; } = "uses";
        public string SpecialActionVerb { get; set; } = "uses";

        // === Healing Dice ===
        public int HealDiceCount { get; set; } = 2;
        public int HealDiceSides { get; set; } = 6;
        public int HealDiceBonus { get; set; } = 4;

        // === Healing / IHealable Support ===
        // Controls whether this character can use healing actions in battle
        public bool CanHeal { get; set; } = false;
        public string HealAbilityName { get; set; } = "Heal";
        public string HealVerbPhrase { get; set; } = "heals for";
        public bool HealUsed { get; set; } = false;

        // === Constructor ===
        /// <summary>
        /// Initializes a new instance of the Character class with base stats.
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

        // === Gear Methods ===
        public GearItem GetEquippedItem(string slot)
        {
            if (string.Equals(slot, "Necklace", StringComparison.OrdinalIgnoreCase))
                return EquippedNecklace;

            if (string.Equals(slot, "Bracelet", StringComparison.OrdinalIgnoreCase))
                return EquippedBracelet;

            if (string.Equals(slot, "Ring", StringComparison.OrdinalIgnoreCase))
                return EquippedRing;

            return null;
        }

        public void EquipGear(GearItem item)
        {
            if (item == null) return;

            GearItem previous = GetEquippedItem(item.Slot);
            if (previous != null)
            {
                RemoveGearStats(previous);
            }

            if (string.Equals(item.Slot, "Necklace", StringComparison.OrdinalIgnoreCase))
            {
                EquippedNecklace = item;
            }
            else if (string.Equals(item.Slot, "Bracelet", StringComparison.OrdinalIgnoreCase))
            {
                EquippedBracelet = item;
            }
            else if (string.Equals(item.Slot, "Ring", StringComparison.OrdinalIgnoreCase))
            {
                EquippedRing = item;
            }

            ApplyGearStats(item);
        }

        public void UnequipGear(string slot)
        {
            GearItem current = GetEquippedItem(slot);
            if (current == null) return;

            RemoveGearStats(current);

            if (string.Equals(slot, "Necklace", StringComparison.OrdinalIgnoreCase))
            {
                EquippedNecklace = null;
            }
            else if (string.Equals(slot, "Bracelet", StringComparison.OrdinalIgnoreCase))
            {
                EquippedBracelet = null;
            }
            else if (string.Equals(slot, "Ring", StringComparison.OrdinalIgnoreCase))
            {
                EquippedRing = null;
            }
        }

        private void ApplyGearStats(GearItem item)
        {
            if (item.BonusMaxHealth != 0)
            {
                MaxHealth = Math.Max(1, MaxHealth + item.BonusMaxHealth);
                if (item.BonusMaxHealth > 0)
                {
                    Health += item.BonusMaxHealth;
                }
                if (Health > MaxHealth)
                {
                    Health = MaxHealth;
                }
            }

            AttackPower += item.BonusAttackPower;
            DefencePower += item.BonusDefencePower;

            if (item.CooldownReduction > 0)
            {
                SpecialCooldownDuration = Math.Max(1, SpecialCooldownDuration - item.CooldownReduction);
            }
        }

        private void RemoveGearStats(GearItem item)
        {
            if (item.BonusMaxHealth != 0)
            {
                MaxHealth = Math.Max(1, MaxHealth - item.BonusMaxHealth);
                if (Health > MaxHealth)
                {
                    Health = MaxHealth;
                }
            }

            AttackPower -= item.BonusAttackPower;
            DefencePower -= item.BonusDefencePower;

            if (item.CooldownReduction > 0)
            {
                SpecialCooldownDuration += item.CooldownReduction;
            }
        }

        /// <summary>
        /// Applies per-turn healing from equipped gear if alive and injured.
        /// </summary>
        public void ApplyTurnStartGearHeal()
        {
            if (!IsAlive || Health >= MaxHealth) return;

            List<GearItem> equippedItems = new List<GearItem>();
            if (EquippedNecklace != null) equippedItems.Add(EquippedNecklace);
            if (EquippedBracelet != null) equippedItems.Add(EquippedBracelet);
            if (EquippedRing != null) equippedItems.Add(EquippedRing);

            foreach (GearItem item in equippedItems)
            {
                if (Health >= MaxHealth) break;

                if (item.HealPerTurnDiceCount > 0 && item.HealPerTurnDiceSides > 0)
                {
                    int rolledHeal = RollDice(item.HealPerTurnDiceCount, item.HealPerTurnDiceSides) + item.HealPerTurnBonus;
                    if (rolledHeal < 1) rolledHeal = 1;

                    int actualHeal = Math.Min(rolledHeal, MaxHealth - Health);
                    if (actualHeal > 0)
                    {
                        Health += actualHeal;
                        WriteColored($"[{item.Name}] ", ConsoleColor.Cyan);
                        Console.WriteLine($"{Name} regenerates {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
                    }
                }
            }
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

        public void ResetDefendCooldown()
        {
            DefendCooldownRemaining = 0;
            IsDefending = false;
            LastDefendOutcome = string.Empty;
        }

        public void StartDefendCooldown()
        {
            if (DefendCooldownDuration > 0)
            {
                DefendCooldownRemaining = DefendCooldownDuration;
            }
        }

        public void TickDefendCooldown()
        {
            if (DefendCooldownRemaining > 0)
            {
                DefendCooldownRemaining--;
            }
        }

        /// <summary>
        /// Applies final calculated damage to the character.
        /// </summary>
        public void TakeDamage(int damage)
        {
            LastDefendOutcome = string.Empty;

            if (damage < 1) damage = 1; // Minimum 1 damage

            if (IsDefending)
            {
                IsDefending = false;
                int roll = rng.Next(1, 101);

                if (roll <= 75) // 75% chance to block everything
                {
                    LastDefendOutcome = "SUCCESS";
                    return;
                }
                else // 25% chance to fail -> only blocks 50% (takes 50% damage)
                {
                    LastDefendOutcome = "FAIL";
                    damage = Math.Max(1, (int)Math.Round(damage * 0.5, MidpointRounding.AwayFromZero));
                }
            }

            Health -= damage;
            if (Health < 0) Health = 0;
        }

        // === Healing Methods ===
        public int CalculateHealAmount()
        {
            int levelBonus = (Level - 1) * 4; // +0 at Lv.1, +8 at Lv.3, +16 at Lv.5, +24 at Lv.7
            int rolled = RollDice(HealDiceCount, HealDiceSides) + HealDiceBonus + levelBonus;
            return rolled < 1 ? 1 : rolled;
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
            if (!string.IsNullOrEmpty(LastDiceRollText))
            {
                Console.WriteLine($"Dice roll: {LastDiceRollText}");
            }

            int actualHeal = Math.Min(amount, MaxHealth - Health);
            Health += actualHeal;

            Console.Write($"{Name} uses ");
            WriteColored(abilityName, ConsoleColor.Green);
            Console.Write($" and {HealVerbPhrase} ");
            WriteColored($"{actualHeal} HP", ConsoleColor.Green);
            Console.WriteLine($"! (Current HP: {Health}/{MaxHealth})");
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
            int rawDamage = rolledDice + AttackPower;
            int damage = rawDamage - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>Calculates max-dice critical normal attack damage against a target.</summary>
        public int CalculateMaxNormalDamage(Character target)
        {
            int maxDiceTotal = (NormalDiceCount * NormalDiceSides) + NormalDiceBonus;
            int rawDamage = maxDiceTotal + AttackPower;
            int damage = rawDamage - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>Executes a normal attack against a target character.</summary>
        public void UseNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            int maxCritDamage = CalculateMaxNormalDamage(target);
            string verb = string.IsNullOrEmpty(NormalActionVerb) ? "uses" : NormalActionVerb;
            ExecuteAttack(
                Name,
                verb,
                NormalAttackName,
                target,
                normalDamage,
                NormalDamageType,
                NormalDiceCount,
                NormalDiceSides,
                maxCritDamage);
        }

        /// <summary>Calculates special ability damage against a target before casting.</summary>
        public int CalculateSpecialDamage(Character target)
        {
            int rolledDice = RollDice(SpecialDiceCount, SpecialDiceSides) + SpecialDiceBonus;
            int rawDamage = rolledDice + AttackPower;
            int damage = rawDamage - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>Calculates max-dice critical special ability damage against a target.</summary>
        public int CalculateMaxSpecialDamage(Character target)
        {
            int maxDiceTotal = (SpecialDiceCount * SpecialDiceSides) + SpecialDiceBonus;
            int rawDamage = maxDiceTotal + AttackPower;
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

            SpecialCooldownRemaining = SpecialCooldownDuration;
            int specialDamage = CalculateSpecialDamage(target);
            int maxCritDamage = CalculateMaxSpecialDamage(target);
            string verb = string.IsNullOrEmpty(SpecialActionVerb) ? "uses" : SpecialActionVerb;
            ExecuteAttack(
                Name,
                verb,
                SpecialAttackName,
                target,
                specialDamage,
                SpecialDamageType,
                SpecialDiceCount,
                SpecialDiceSides,
                maxCritDamage);
        }

        // Tracks outcome and roll breakdown from the most recent attack/roll
        public bool LastAttackMissed { get; private set; }
        public bool LastAttackCrit { get; private set; }
        public int LastAttackRolledDamage { get; private set; }
        public string LastDiceRollText { get; private set; } = string.Empty;
        public string LastCritDiceRollText { get; private set; } = string.Empty;

        private string BuildMaxDiceRollText(int diceCount, int diceSides)
        {
            if (diceCount < 1 || diceSides < 1)
            {
                return string.Empty;
            }

            List<int> maxRolls = new List<int>();
            for (int i = 0; i < diceCount; i++)
            {
                maxRolls.Add(diceSides);
            }

            return "[" + string.Join(", ", maxRolls) + "]";
        }

        private int CalculateHitChance(
            int baseDamage,
            int diceCount,
            int diceSides,
            int maxCritDamage)
        {
            int roll = rng.Next(1, 101);
            LastAttackMissed = false;
            LastAttackCrit = false;
            LastCritDiceRollText = string.Empty;

            if (roll <= 7) // ~7% miss chance
            {
                LastAttackMissed = true;
                return 0;
            }

            if (roll >= 94) // ~7% crit chance -> overrides dice to max values
            {
                LastAttackCrit = true;
                LastCritDiceRollText = BuildMaxDiceRollText(diceCount, diceSides);
                return maxCritDamage < 1 ? 1 : maxCritDamage;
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
        /// Increases the character's level, boosts max health, restores health, and raises the next XP threshold.
        /// </summary>
        public void LevelUp()
        {
            Level++;
            MaxHealth += HealthIncrement;
            Health = MaxHealth;
            ExperienceToNextLevel += XpThresholdIncrement;

            Console.WriteLine($"*** {Name} reached Level {Level}! (+{HealthIncrement} Max HP) ***");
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
            string details = $"ID: {Id,-3} | Lv.{Level,-2} | {Name,-17}{xpText} | HP: {Health}/{MaxHealth,-4} | Atk: {AttackPower,-3} | Def: {DefencePower,-3} | Gold: {Gold}g | Normal: {NormalAttackName,-14} | Special: {SpecialAttackName} ({SpecialCooldownDuration}t CD)";

            if (CanHeal)
            {
                details += $" | Heal: {HealAbilityName}";
            }

            return details;
        }

        private void WriteEquippedSlotLine(string label, GearItem item)
        {
            Console.Write($" {label,-9} ");
            if (item == null)
            {
                WriteColored("None", ConsoleColor.DarkGray);
            }
            else
            {
                WriteColored(item.Name, item.GetRarityColor());
            }
            Console.WriteLine();
        }

        public void DisplayDetails()
        {
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($" {Name}  |  ID: {Id}  |  Level {Level}  |  Gold: {Gold}g");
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

            WriteEquippedSlotLine("Necklace:", EquippedNecklace);
            WriteEquippedSlotLine("Bracelet:", EquippedBracelet);
            WriteEquippedSlotLine("Ring:", EquippedRing);

            Console.WriteLine($" Normal Attack:  {NormalAttackName} ({NormalDamageType})");
            Console.WriteLine($" Special Attack: {SpecialAttackName} ({SpecialDamageType}, {SpecialCooldownDuration}-turn CD)");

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
            switch (damageType?.ToLower())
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
            string attackerName,
            string actionVerb,
            string abilityName,
            Character target,
            int damage,
            string damageType,
            int diceCount = 2,
            int diceSides = 10,
            int maxCritDamage = -1)
        {
            int fallbackMax = Math.Max(1, (diceCount * diceSides) + AttackPower - target.DefencePower);
            int resolvedMaxCritDamage = maxCritDamage >= 0 ? maxCritDamage : fallbackMax;

            int rolledDamage = CalculateHitChance(damage, diceCount, diceSides, resolvedMaxCritDamage);
            LastAttackRolledDamage = rolledDamage;
            ConsoleColor color = GetDamageColor(damageType);

            Console.Write($"{attackerName} {actionVerb} ");
            WriteColored(abilityName, color);
            Console.WriteLine(".");

            if (LastAttackMissed)
            {
                Console.Write($"{attackerName}'s {abilityName} missed {target.Name}. ");
                WriteColored("[CRITICAL MISS!]", ConsoleColor.Red);
                Console.WriteLine();
                return;
            }

            if (!string.IsNullOrEmpty(LastDiceRollText))
            {
                Console.WriteLine($"Dice roll: {LastDiceRollText}");
            }

            if (LastAttackCrit && !string.IsNullOrEmpty(LastCritDiceRollText))
            {
                Console.WriteLine($"Max crit dice: {LastCritDiceRollText}");
            }

            target.TakeDamage(rolledDamage);

            int effectiveDamage = rolledDamage;
            if (target.LastDefendOutcome == "SUCCESS")
            {
                effectiveDamage = 0;
            }
            else if (target.LastDefendOutcome == "FAIL")
            {
                effectiveDamage = Math.Max(1, (int)Math.Round(rolledDamage * 0.5, MidpointRounding.AwayFromZero));
            }

            Console.Write($"{target.Name} was hit for ");
            WriteColored($"{effectiveDamage} {damageType} damage", color);
            Console.Write(".");

            if (LastAttackCrit)
            {
                Console.Write(" ");
                WriteColored("(CRITICAL HIT!)", ConsoleColor.Green);
            }

            if (target.LastDefendOutcome == "SUCCESS")
            {
                Console.Write(" ");
                WriteColored("[SUCCESS!]", ConsoleColor.Green);
            }
            else if (target.LastDefendOutcome == "FAIL")
            {
                Console.Write(" ");
                WriteColored("[FAIL!]", ConsoleColor.Red);
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Restores saved gold, owned gear, and equipped gear slots when loading from a save file
        /// without double-applying already-saved MaxHealth/AttackPower/DefencePower bonuses.
        /// </summary>
        public void ApplySavedGearState(
            int savedGold,
            List<int> ownedGearIds,
            int? equippedNecklaceId,
            int? equippedBraceletId,
            int? equippedRingId,
            List<GearItem> catalog)
        {
            Gold = savedGold;
            OwnedGear = new List<GearItem>();
            EquippedNecklace = null;
            EquippedBracelet = null;
            EquippedRing = null;

            if (ownedGearIds != null && catalog != null)
            {
                foreach (int id in ownedGearIds)
                {
                    GearItem match = catalog.Find(g => g.Id == id);
                    if (match != null && !OwnedGear.Exists(g => g.Id == match.Id))
                    {
                        OwnedGear.Add(match);
                    }
                }
            }

            if (equippedNecklaceId.HasValue)
            {
                GearItem neck = OwnedGear.Find(g => g.Id == equippedNecklaceId.Value);
                if (neck != null)
                {
                    EquippedNecklace = neck;
                    if (neck.CooldownReduction > 0)
                    {
                        SpecialCooldownDuration = Math.Max(1, SpecialCooldownDuration - neck.CooldownReduction);
                    }
                }
            }

            if (equippedBraceletId.HasValue)
            {
                GearItem bracelet = OwnedGear.Find(g => g.Id == equippedBraceletId.Value);
                if (bracelet != null)
                {
                    EquippedBracelet = bracelet;
                    if (bracelet.CooldownReduction > 0)
                    {
                        SpecialCooldownDuration = Math.Max(1, SpecialCooldownDuration - bracelet.CooldownReduction);
                    }
                }
            }

            if (equippedRingId.HasValue)
            {
                GearItem ring = OwnedGear.Find(g => g.Id == equippedRingId.Value);
                if (ring != null)
                {
                    EquippedRing = ring;
                    if (ring.CooldownReduction > 0)
                    {
                        SpecialCooldownDuration = Math.Max(1, SpecialCooldownDuration - ring.CooldownReduction);
                    }
                }
            }

            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }
        }
    }
}