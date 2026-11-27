using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal class GameManager
    {
        public List<Character> HeroRoster { get; set; }
        public List<Character> EnemyRoster { get; set; }

        public GameManager()
        {
            ResetHeroRoster();
            ResetEnemyRoster();
            ApplySavedHeroProgress();
        }

        public void ResetHeroRoster()
        {
            HeroRoster = new List<Character>
            {
                new Paladin(1, "Holy Paladin"),
                new Rogue(2, "Assassin Rogue"),
                new Wizard(3, "Fire Wizard")
            };
        }

        public void ResetEnemyRoster()
        {
            EnemyRoster = new List<Character>
            {
                // Level 1 Enemies
                new Wolf(101, "Scrawny Wolf"),
                new Goblin(102, "Goblin Scout"),
                new Spider(103, "Cave Spider"),

                // Level 3 Enemies
                new Skeleton(304, "Skeleton Warrior"),
                new Orc(305, "Orc Brute"),
                new Golem(306, "Ice Golem"),

                // Level 5 Enemies
                new Lich(507, "Undead Sorceror"),
                new Giant(508, "Hill Giant"),
                new Demon(509, "Hell Knight"),

                // Level 7 Boss
                new Dragon(710, "Ancient Dragon")
            };
        }

        private void ApplySavedHeroProgress()
        {
            FileManager fileManager = new FileManager();
            List<CharacterSave> savedRoster = fileManager.LoadRoster();

            foreach (CharacterSave save in savedRoster)
            {
                Character matchedHero = null;

                foreach (Character hero in HeroRoster)
                {
                    if (hero.Id == save.Id || hero.Name == save.Name)
                    {
                        matchedHero = hero;
                        break;
                    }
                }

                if (matchedHero != null)
                {
                    matchedHero.Level = save.Level;
                    matchedHero.Experience = save.Experience;
                    matchedHero.ExperienceToNextLevel = save.ExperienceToNextLevel;
                    matchedHero.MaxHealth = save.MaxHealth;
                    matchedHero.Health = save.Health;
                    matchedHero.AttackPower = save.AttackPower;
                    matchedHero.DefencePower = save.DefencePower;
                }
            }
        }

        /// <summary>
        /// Sorts a list of characters in ascending order by attack power using bubble sort.
        /// </summary>
        public void BubbleSortByAttackPower(List<Character> list)
        {
            if (list == null || list.Count < 2)
                return;

            for (int i = 0; i < list.Count - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (list[j].AttackPower < list[j + 1].AttackPower)
                    {
                        Character temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }

        /// <summary>
        /// Sorts a list of characters in ascending order by total HP using bubble sort.
        /// </summary>
        public void BubbleSortByMaxHealth(List<Character> list)
        {
            if (list == null || list.Count < 2)
                return;

            for (int i = 0; i < list.Count - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (list[j].MaxHealth < list[j + 1].MaxHealth)
                    {
                        Character temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }

        /// <summary>
        /// Sorts a list of characters in ascending order by defence power using bubble sort.
        /// </summary>
        public void BubbleSortByDefencePower(List<Character> list)
        {
            if (list == null || list.Count < 2)
                return;

            for (int i = 0; i < list.Count - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (list[j].DefencePower < list[j + 1].DefencePower)
                    {
                        Character temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }
    }
}