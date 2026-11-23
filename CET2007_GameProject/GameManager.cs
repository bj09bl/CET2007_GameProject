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

            EnemyRoster = new List<Character>
            {
                new Goblin(99, "Goblin Brute"),
                new Skeleton(98, "Skeleton Warrior"),
                new Dragon(97, "Ancient Dragon")
            };

            ApplySavedHeroProgress();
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

        public void ResetHeroRoster()
        {
            HeroRoster = new List<Character>
            {
                new Paladin(1, "Holy Paladin"),
                new Rogue(2, "Assassin Rogue"),
                new Wizard(3, "Fire Wizard")
            };
        }
    }
}