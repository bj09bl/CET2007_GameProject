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
            HeroRoster = new List<Character>
            {
                new Paladin(1, "Holy Paladin"),
                new Rogue(2, "Assassin Rogue"),
                new Wizard(3, "Fire Wizard")
            };

            EnemyRoster = new List<Character>
            {
                new Goblin(99, "Goblin Brute"),
                new Skeleton(98, "Skeleton Warrior"),
                new Dragon(97, "Ancient Dragon")
            };
        }
    }
}
