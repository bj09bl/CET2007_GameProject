using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Factory class responsible for creating configured hero and enemy Character instances.
    /// </summary>
    public static class CharacterFactory
    {
        /// <summary>
        /// Creates the default list of playable hero characters.
        /// </summary>
        public static List<Character> CreateDefaultHeroes()
        {
            return new List<Character>
            {
                CreatePaladin(1, "Holy Paladin"),
                CreateRogue(2, "Assassin Rogue"),
                CreateWizard(3, "Fire Wizard")
            };
        }

        /// <summary>
        /// Creates the default tiered list of enemy characters and boss.
        /// </summary>
        public static List<Character> CreateDefaultEnemies()
        {
            return new List<Character>
            {
                // Level 1 Enemies
                CreateWolf(101, "Scrawny Wolf"),
                CreateGoblin(102, "Goblin Scout"),
                CreateSpider(103, "Cave Spider"),

                // Level 3 Enemies
                CreateSkeleton(304, "Skeleton Warrior"),
                CreateOrc(305, "Orc Brute"),
                CreateGolem(306, "Ice Golem"),

                // Level 5 Enemies
                CreateLich(507, "Undead Sorceror"),
                CreateGiant(508, "Hill Giant"),
                CreateDemon(509, "Demon Knight"),

                // Level 7 Boss
                CreateDragon(710, "Ancient Dragon")
            };
        }

        // === Heroes ===

        /// <summary>
        /// Creates a tanky Paladin hero character with high defence and health.
        /// </summary>
        public static Character CreatePaladin(int id, string name)
        {
            return new Character(id, name, health: 65, attackPower: 3, defencePower: 5)
            {
                Description = "A Paladin character with high defense and health.",
                DefendAbilityName = "Shield Block",
                DefendDamageType = "blunt",
                CanHeal = true,
                HealAbilityName = "Bandage Wounds",
                HealVerbPhrase = "heals for",
                HealDiceCount = 2,
                HealDiceSides = 8,
                HealDiceBonus = 6,
                HealUsed = false,
                NormalDamageType = "slash",
                NormalAttackName = "Sword Slash",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                SpecialDamageType = "radiant",
                SpecialAttackName = "Divine Smite",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 4,
                SpecialDiceSides = 8,
                SpecialCooldownDuration = 3
            };
        }

        /// <summary>
        /// Creates a Rogue hero character with high attack power and moderate agility.
        /// </summary>
        public static Character CreateRogue(int id, string name)
        {
            return new Character(id, name, health: 55, attackPower: 4, defencePower: 4)
            {
                Description = "A Rogue character with high attack power and low defence power.",
                DefendAbilityName = "Parry",
                DefendDamageType = "pierce",
                NormalDamageType = "pierce",
                NormalAttackName = "Dagger Slash",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                SpecialDamageType = "poison",
                SpecialAttackName = "Sneak attack",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 6,
                SpecialDiceSides = 6,
                SpecialCooldownDuration = 3
            };
        }

        /// <summary>
        /// Creates a Wizard hero character focused on high-damage spells with low health and defence.
        /// </summary>
        public static Character CreateWizard(int id, string name)
        {
            return new Character(id, name, health: 45, attackPower: 5, defencePower: 3)
            {
                Description = "A Wizard character with low health but powerful damage-dealing spells.",
                DefendAbilityName = "Mage Armor",
                DefendDamageType = "ice",
                CanHeal = true,
                HealAbilityName = "Potion",
                HealVerbPhrase = "restores",
                HealDiceCount = 2,
                HealDiceSides = 8,
                HealDiceBonus = 6,
                HealUsed = false,
                NormalDamageType = "force",
                NormalAttackName = "Magic Missile",
                NormalActionVerb = "casts",
                NormalDiceCount = 4,
                NormalDiceSides = 4,
                NormalDiceBonus = 4, // 4d4 + 4
                SpecialDamageType = "fire",
                SpecialAttackName = "Fireball",
                SpecialActionVerb = "casts",
                SpecialDiceCount = 8,
                SpecialDiceSides = 6,
                SpecialCooldownDuration = 4
            };
        }

        // === Level 1 Enemies ===

        /// <summary>
        /// Creates a Level 1 Wolf enemy character.
        /// </summary>
        public static Character CreateWolf(int id, string name = "Scrawny Wolf")
        {
            return new Character(id, name, health: 36, attackPower: 2, defencePower: 2)
            {
                Level = 1,
                Description = "Level 1 beast enemy with agile claw and bite attacks.",
                ShowExperience = false,
                NormalDamageType = "slash",
                NormalAttackName = "Savage Attack",
                NormalActionVerb = "uses",
                NormalDiceCount = 1,
                NormalDiceSides = 10,
                NormalDiceBonus = 2, // 1d10 + 2
                SpecialDamageType = "necrotic",
                SpecialAttackName = "Feral Bite",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 2,
                SpecialDiceSides = 8,
                SpecialCooldownDuration = 2
            };
        }

        /// <summary>
        /// Creates a Level 1 Goblin enemy character.
        /// </summary>
        public static Character CreateGoblin(int id, string name = "Goblin Scout")
        {
            return new Character(id, name, health: 40, attackPower: 3, defencePower: 2)
            {
                Level = 1,
                Description = "Level 1 starter enemy with low defense and moderate attack power.",
                ShowExperience = false,
                NormalDamageType = "slash",
                NormalAttackName = "Frenzied Attack",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 6,
                NormalDiceBonus = 2, // 2d6 + 2
                SpecialDamageType = "poison",
                SpecialAttackName = "Acid Arrow",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 2,
                SpecialDiceSides = 8,
                SpecialDiceBonus = 2, // 2d8 + 2
                SpecialCooldownDuration = 2
            };
        }

        /// <summary>
        /// Creates a Level 1 Spider enemy character.
        /// </summary>
        public static Character CreateSpider(int id, string name = "Cave Spider")
        {
            return new Character(id, name, health: 44, attackPower: 3, defencePower: 3)
            {
                Level = 1,
                Description = "Level 1 venomous arachnid enemy with poison-based attacks.",
                ShowExperience = false,
                NormalDamageType = "poison",
                NormalAttackName = "Venomous Bite",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 6,
                NormalDiceBonus = 3, // 2d6 + 3
                SpecialDamageType = "poison",
                SpecialAttackName = "Poison Spit",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 3,
                SpecialDiceSides = 6,
                SpecialCooldownDuration = 3
            };
        }

        // === Level 3 Enemies ===

        /// <summary>
        /// Creates a Level 3 Skeleton enemy character.
        /// </summary>
        public static Character CreateSkeleton(int id, string name = "Skeleton Warrior")
        {
            return new Character(id, name, health: 62, attackPower: 4, defencePower: 4)
            {
                Level = 3,
                Description = "Level 3 mid-tier enemy with tougher armor and stronger attacks than the Goblin.",
                ShowExperience = false,
                NormalDamageType = "slash",
                NormalAttackName = "Bone Slash",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 8,
                NormalDiceBonus = 3, // 2d8 + 3
                SpecialDamageType = "necrotic",
                SpecialAttackName = "Shadow Strike",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 3,
                SpecialDiceSides = 8,
                SpecialDiceBonus = 2, // 3d8 + 2
                SpecialCooldownDuration = 3
            };
        }

        /// <summary>
        /// Creates a Level 3 Orc enemy character.
        /// </summary>
        public static Character CreateOrc(int id, string name = "Orc Brute")
        {
            return new Character(id, name, health: 70, attackPower: 5, defencePower: 5)
            {
                Level = 3,
                Description = "Level 3 heavy blunt bruiser with crushing melee strikes.",
                ShowExperience = false,
                NormalDamageType = "blunt",
                NormalAttackName = "Club Smash",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 8,
                NormalDiceBonus = 4, // 2d8 + 4
                SpecialDamageType = "blunt",
                SpecialAttackName = "Crushing Blow",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 3,
                SpecialDiceSides = 8,
                SpecialDiceBonus = 2, // 3d8 + 2
                SpecialCooldownDuration = 3
            };
        }

        /// <summary>
        /// Creates a Level 3 Golem enemy character.
        /// </summary>
        public static Character CreateGolem(int id, string name = "Ice Golem")
        {
            return new Character(id, name, health: 74, attackPower: 5, defencePower: 6)
            {
                Level = 3,
                Description = "Level 3 construct enemy wielding frost and ice attacks.",
                ShowExperience = false,
                NormalDamageType = "ice",
                NormalAttackName = "Frost Fist",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 8,
                NormalDiceBonus = 4, // 2d8 + 4
                SpecialDamageType = "ice",
                SpecialAttackName = "Ice Storm",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 4,
                SpecialDiceSides = 6,
                SpecialDiceBonus = 2, // 4d6 + 2
                SpecialCooldownDuration = 4
            };
        }

        // === Level 5 Enemies ===

        /// <summary>
        /// Creates a Level 5 Lich enemy character.
        /// </summary>
        public static Character CreateLich(int id, string name = "Undead Sorceror")
        {
            return new Character(id, name, health: 94, attackPower: 7, defencePower: 4)
            {
                Level = 5,
                Description = "Level 5 spellcaster enemy combining necrotic and lightning attacks.",
                ShowExperience = false,
                NormalDamageType = "necrotic",
                NormalAttackName = "Ray of Sickness",
                NormalActionVerb = "casts",
                NormalDiceCount = 2,
                NormalDiceSides = 8,
                NormalDiceBonus = 4, // 2d8 + 4
                SpecialDamageType = "lightning",
                SpecialAttackName = "Lightning Bolt",
                SpecialActionVerb = "casts",
                SpecialDiceCount = 8,
                SpecialDiceSides = 6,
                SpecialDiceBonus = 2, // 8d6 + 2
                SpecialCooldownDuration = 4
            };
        }

        /// <summary>
        /// Creates a Level 5 Giant enemy character.
        /// </summary>
        public static Character CreateGiant(int id, string name = "Hill Giant")
        {
            return new Character(id, name, health: 102, attackPower: 7, defencePower: 5)
            {
                Level = 5,
                Description = "Level 5 giant enemy using blunt stomps and piercing charges.",
                ShowExperience = false,
                NormalDamageType = "blunt",
                NormalAttackName = "Earthquake Stomp",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                NormalDiceBonus = 3, // 2d10 + 3
                SpecialDamageType = "pierce",
                SpecialAttackName = "Reckless Charge",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 4,
                SpecialDiceSides = 8,
                SpecialDiceBonus = 2, // 4d8 + 2
                SpecialCooldownDuration = 4
            };
        }

        /// <summary>
        /// Creates a Level 5 Demon enemy character.
        /// </summary>
        public static Character CreateDemon(int id, string name = "Demon Knight")
        {
            return new Character(id, name, health: 108, attackPower: 7, defencePower: 6)
            {
                Level = 5,
                Description = "Level 5 fiendish knight wielding fire and radiant abilities.",
                ShowExperience = false,
                NormalDamageType = "fire",
                NormalAttackName = "Flame Blade",
                NormalActionVerb = "uses",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                NormalDiceBonus = 4, // 2d10 + 4
                SpecialDamageType = "radiant",
                SpecialAttackName = "Sun Beam",
                SpecialActionVerb = "casts",
                SpecialDiceCount = 5,
                SpecialDiceSides = 6,
                SpecialDiceBonus = 3, // 5d6 + 3
                SpecialCooldownDuration = 5
            };
        }

        // === Level 7 Boss ===

        /// <summary>
        /// Creates a Level 7 Dragon boss enemy character.
        /// </summary>
        public static Character CreateDragon(int id, string name = "Ancient Dragon")
        {
            return new Character(id, name, health: 175, attackPower: 8, defencePower: 6)
            {
                Level = 7,
                Description = "Level 7 boss enemy with high stats, blunt tail attacks, and fire breath.",
                ShowExperience = false,
                NormalDamageType = "pierce",
                NormalAttackName = "Jagged Bite",
                NormalActionVerb = "uses",
                NormalDiceCount = 3,
                NormalDiceSides = 10,
                NormalDiceBonus = 4, // 3d10 + 4
                SpecialDamageType = "fire",
                SpecialAttackName = "Fire Breath",
                SpecialActionVerb = "uses",
                SpecialDiceCount = 14,
                SpecialDiceSides = 6,
                SpecialDiceBonus = 4, // 14d6 + 4
                SpecialCooldownDuration = 6
            };
        }
    }
}