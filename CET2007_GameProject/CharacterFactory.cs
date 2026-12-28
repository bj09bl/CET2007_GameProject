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
            return new Character(id, name, health: 60, attackPower: 13, defencePower: 8)
            {
                Description = "A Paladin character with high defense and health.",
                DefendAbilityName = "Shield Block",
                DefendDamageType = "blunt",
                CanHeal = true,
                HealAbilityName = "Bandage Wounds",
                HealVerbPhrase = "heals for",
                HealUsed = false,
                NormalDamageType = "slash",
                NormalAttackName = "Sword Slash",
                NormalAttackPrefix = $"{name} swings a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                SpecialDamageType = "radiant",
                SpecialAttackName = "Divine Smite",
                SpecialAttackPrefix = $"{name} delivers a ",
                SpecialAttackPreposition = " to",
                SpecialDiceCount = 4,
                SpecialDiceSides = 8
            };
        }

        /// <summary>
        /// Creates a Rogue hero character with high attack power and moderate agility.
        /// </summary>
        public static Character CreateRogue(int id, string name)
        {
            return new Character(id, name, health: 55, attackPower: 15, defencePower: 6)
            {
                Description = "A Rogue character with high attack power and low defence power.",
                DefendAbilityName = "Parry",
                DefendDamageType = "pierce",
                NormalDamageType = "pierce",
                NormalAttackName = "Dagger Slash",
                NormalAttackPrefix = $"{name} strikes with a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                SpecialDamageType = "poison",
                SpecialAttackName = "Sneak attack",
                SpecialAttackPrefix = $"{name} executes a ",
                SpecialAttackPreposition = " on",
                SpecialDiceCount = 5,
                SpecialDiceSides = 6
            };
        }

        /// <summary>
        /// Creates a Wizard hero character focused on high-damage spells with low health and defence.
        /// </summary>
        public static Character CreateWizard(int id, string name)
        {
            return new Character(id, name, health: 50, attackPower: 17, defencePower: 4)
            {
                Description = "A Wizard character with low health but powerful damage-dealing spells.",
                DefendAbilityName = "Mage Armor",
                DefendDamageType = "ice",
                CanHeal = true,
                HealAbilityName = "Potion",
                HealVerbPhrase = "restores",
                HealUsed = false,
                NormalDamageType = "force",
                NormalAttackName = "Magic Missile",
                NormalAttackPrefix = $"{name} casts a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 4,
                NormalDiceSides = 4,
                NormalDiceBonus = 4, // 4d4 + 4
                SpecialDamageType = "fire",
                SpecialAttackName = "Fireball",
                SpecialAttackPrefix = $"{name} hurls a ",
                SpecialAttackPreposition = " at",
                SpecialDiceCount = 4,
                SpecialDiceSides = 10
            };
        }

        // === Level 1 Enemies ===

        /// <summary>
        /// Creates a Level 1 Wolf enemy character.
        /// </summary>
        public static Character CreateWolf(int id, string name = "Scrawny Wolf")
        {
            return new Character(id, name, health: 50, attackPower: 13, defencePower: 4)
            {
                Level = 1,
                Description = "Level 1 beast enemy with agile claw and bite attacks.",
                ShowExperience = false,
                NormalDamageType = "slash",
                NormalAttackName = "Savage Attack",
                NormalAttackPrefix = $"{name} lunges with a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 2,
                NormalDiceSides = 8,
                SpecialDamageType = "necrotic",
                SpecialAttackName = "Feral Bite",
                SpecialAttackPrefix = $"{name} sinks in a ",
                SpecialAttackPreposition = " on",
                SpecialDiceCount = 3,
                SpecialDiceSides = 6
            };
        }

        /// <summary>
        /// Creates a Level 1 Goblin enemy character.
        /// </summary>
        public static Character CreateGoblin(int id, string name = "Goblin Scout")
        {
            return new Character(id, name, health: 55, attackPower: 14, defencePower: 5)
            {
                Level = 1,
                Description = "Level 1 starter enemy with low defense and moderate attack power.",
                ShowExperience = false,
                NormalDamageType = "slash",
                NormalAttackName = "Frenzied Attack",
                NormalAttackPrefix = $"{name} unleashes a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 2,
                NormalDiceSides = 8,
                SpecialDamageType = "poison",
                SpecialAttackName = "Acid Arrow",
                SpecialAttackPrefix = $"{name} executes a ",
                SpecialAttackPreposition = " on",
                SpecialDiceCount = 3,
                SpecialDiceSides = 6
            };
        }

        /// <summary>
        /// Creates a Level 1 Spider enemy character.
        /// </summary>
        public static Character CreateSpider(int id, string name = "Cave Spider")
        {
            return new Character(id, name, health: 60, attackPower: 15, defencePower: 6)
            {
                Level = 1,
                Description = "Level 1 venomous arachnid enemy with poison-based attacks.",
                ShowExperience = false,
                NormalDamageType = "poison",
                NormalAttackName = "Venomous Bite",
                NormalAttackPrefix = $"{name} strikes with a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 2,
                NormalDiceSides = 6,
                NormalDiceBonus = 3, // 2d6 + 3
                SpecialDamageType = "poison",
                SpecialAttackName = "Poison Spit",
                SpecialAttackPrefix = $"{name} launches ",
                SpecialAttackPreposition = " at",
                SpecialDiceCount = 3,
                SpecialDiceSides = 6
            };
        }

        // === Level 3 Enemies ===

        /// <summary>
        /// Creates a Level 3 Skeleton enemy character.
        /// </summary>
        public static Character CreateSkeleton(int id, string name = "Skeleton Warrior")
        {
            return new Character(id, name, health: 85, attackPower: 16, defencePower: 7)
            {
                Level = 3,
                Description = "Level 3 mid-tier enemy with tougher armor and stronger attacks than the Goblin.",
                ShowExperience = false,
                NormalDamageType = "slash",
                NormalAttackName = "Bone Slash",
                NormalAttackPrefix = $"{name} slashes with a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                SpecialDamageType = "necrotic",
                SpecialAttackName = "Shadow Strike",
                SpecialAttackPrefix = $"{name} unleashes a ",
                SpecialAttackPreposition = " on",
                SpecialDiceCount = 4,
                SpecialDiceSides = 8
            };
        }

        /// <summary>
        /// Creates a Level 3 Orc enemy character.
        /// </summary>
        public static Character CreateOrc(int id, string name = "Orc Brute")
        {
            return new Character(id, name, health: 90, attackPower: 17, defencePower: 8)
            {
                Level = 3,
                Description = "Level 3 heavy blunt bruiser with crushing melee strikes.",
                ShowExperience = false,
                NormalDamageType = "blunt",
                NormalAttackName = "Club Smash",
                NormalAttackPrefix = $"{name} swings a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                SpecialDamageType = "blunt",
                SpecialAttackName = "Crushing Blow",
                SpecialAttackPrefix = $"{name} delivers a ",
                SpecialAttackPreposition = " to",
                SpecialDiceCount = 4,
                SpecialDiceSides = 8
            };
        }

        /// <summary>
        /// Creates a Level 3 Golem enemy character.
        /// </summary>
        public static Character CreateGolem(int id, string name = "Ice Golem")
        {
            return new Character(id, name, health: 95, attackPower: 18, defencePower: 9)
            {
                Level = 3,
                Description = "Level 3 construct enemy wielding frost and ice attacks.",
                ShowExperience = false,
                NormalDamageType = "ice",
                NormalAttackName = "Frost Fist",
                NormalAttackPrefix = $"{name} slams a ",
                NormalAttackPreposition = " into",
                NormalDiceCount = 2,
                NormalDiceSides = 10,
                SpecialDamageType = "ice",
                SpecialAttackName = "Ice Storm",
                SpecialAttackPrefix = $"{name} summons an ",
                SpecialAttackPreposition = " over",
                SpecialDiceCount = 4,
                SpecialDiceSides = 8
            };
        }

        // === Level 5 Enemies ===

        /// <summary>
        /// Creates a Level 5 Lich enemy character.
        /// </summary>
        public static Character CreateLich(int id, string name = "Undead Sorceror")
        {
            return new Character(id, name, health: 120, attackPower: 19, defencePower: 10)
            {
                Level = 5,
                Description = "Level 5 spellcaster enemy combining necrotic and lightning attacks.",
                ShowExperience = false,
                NormalDamageType = "necrotic",
                NormalAttackName = "Ray of Sickness",
                NormalAttackPrefix = $"{name} casts a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 3,
                NormalDiceSides = 6,
                NormalDiceBonus = 2, // 3d6 + 2
                SpecialDamageType = "lightning",
                SpecialAttackName = "Lightning Bolt",
                SpecialAttackPrefix = $"{name} calls down a ",
                SpecialAttackPreposition = " on",
                SpecialDiceCount = 5,
                SpecialDiceSides = 8
            };
        }

        /// <summary>
        /// Creates a Level 5 Giant enemy character.
        /// </summary>
        public static Character CreateGiant(int id, string name = "Hill Giant")
        {
            return new Character(id, name, health: 125, attackPower: 20, defencePower: 11)
            {
                Level = 5,
                Description = "Level 5 giant enemy using blunt stomps and piercing charges.",
                ShowExperience = false,
                NormalDamageType = "blunt",
                NormalAttackName = "Earthquake Stomp",
                NormalAttackPrefix = $"{name} triggers an ",
                NormalAttackPreposition = " against",
                NormalDiceCount = 3,
                NormalDiceSides = 8,
                SpecialDamageType = "pierce",
                SpecialAttackName = "Reckless Charge",
                SpecialAttackPrefix = $"{name} channels a ",
                SpecialAttackPreposition = " onto",
                SpecialDiceCount = 5,
                SpecialDiceSides = 8
            };
        }

        /// <summary>
        /// Creates a Level 5 Demon enemy character.
        /// </summary>
        public static Character CreateDemon(int id, string name = "Demon Knight")
        {
            return new Character(id, name, health: 130, attackPower: 21, defencePower: 12)
            {
                Level = 5,
                Description = "Level 5 fiendish knight wielding fire and radiant abilities.",
                ShowExperience = false,
                NormalDamageType = "fire",
                NormalAttackName = "Flame Blade",
                NormalAttackPrefix = $"{name} swings a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 3,
                NormalDiceSides = 8,
                SpecialDamageType = "radiant",
                SpecialAttackName = "Sun Beam",
                SpecialAttackPrefix = $"{name} channels a ",
                SpecialAttackPreposition = " onto",
                SpecialDiceCount = 5,
                SpecialDiceSides = 8
            };
        }

        // === Level 7 Boss ===

        /// <summary>
        /// Creates a Level 7 Dragon boss enemy character.
        /// </summary>
        public static Character CreateDragon(int id, string name = "Ancient Dragon")
        {
            return new Character(id, name, health: 180, attackPower: 23, defencePower: 14)
            {
                Level = 7,
                Description = "Level 7 boss enemy with high stats, blunt tail attacks, and fire breath.",
                ShowExperience = false,
                NormalDamageType = "pierce",
                NormalAttackName = "Jagged Bite",
                NormalAttackPrefix = $"{name} lashes out with a ",
                NormalAttackPreposition = " at",
                NormalDiceCount = 3,
                NormalDiceSides = 10,
                SpecialDamageType = "fire",
                SpecialAttackName = "Dragon Breath",
                SpecialAttackPrefix = $"{name} unleashes its ",
                SpecialAttackPreposition = " aimed at",
                SpecialDiceCount = 6,
                SpecialDiceSides = 8
            };
        }
    }
}