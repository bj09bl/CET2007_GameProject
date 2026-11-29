using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Manages hero and enemy rosters, saved progress restoration, searching, sorting, and roster inspection menus.
    /// </summary>
    internal class GameManager
    {
        /// <summary>
        /// Gets or sets the list of playable hero characters.
        /// </summary>
        public List<Character> HeroRoster { get; set; }

        /// <summary>
        /// Gets or sets the list of available enemy characters.
        /// </summary>
        public List<Character> EnemyRoster { get; set; }

        /// <summary>
        /// Initializes the hero and enemy rosters and applies any saved hero progress.
        /// </summary>
        public GameManager()
        {
            ResetHeroRoster();
            ResetEnemyRoster();
            ApplySavedHeroProgress();
        }

        /// <summary>
        /// Resets the hero roster to the default set of playable heroes.
        /// </summary>
        public void ResetHeroRoster()
        {
            HeroRoster = new List<Character>
            {
                new Paladin(1, "Holy Paladin"),
                new Rogue(2, "Assassin Rogue"),
                new Wizard(3, "Fire Wizard")
            };
        }

        /// <summary>
        /// Resets the enemy roster to the default tiered set of enemies and boss.
        /// </summary>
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

        /// <summary>
        /// Loads saved hero data from disk and applies matching stats and progression to the hero roster.
        /// </summary>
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
        /// Sorts a list of characters in descending order by total HP using bubble sort.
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
        /// Sorts a list of characters in descending order by defence power using bubble sort.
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

        /// <summary>
        /// Sorts a list of characters alphabetically by name using bubble sort.
        /// </summary>
        public void BubbleSortByName(List<Character> list)
        {
            if (list == null || list.Count < 2)
                return;

            for (int i = 0; i < list.Count - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (string.Compare(list[j].Name, list[j + 1].Name, StringComparison.OrdinalIgnoreCase) > 0)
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
        /// Finds the index of a character in the list by ID using a linear search, or returns -1 if not found.
        /// </summary>
        public int LinearSearchById(List<Character> list, int id)
        {
            if (list == null)
                return -1;

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id == id)
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Finds the index of a character in the list by name using a linear search, or returns -1 if not found.
        /// </summary>
        public int LinearSearchByName(List<Character> list, string name)
        {
            if (list == null || string.IsNullOrWhiteSpace(name))
                return -1;

            string target = name.Trim();

            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].Name, target, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Displays a roster in the console with options to search by ID/name, sort, and inspect character details.
        /// </summary>
        public void ViewRosterWithInspect(string title, List<Character> roster)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== {title} ===");

                foreach (Character character in roster)
                {
                    Console.WriteLine($"- ID: {character.Id,3} | {character}");
                }

                Console.WriteLine("\n1) Search roster");
                Console.WriteLine("2) Sort roster");
                Console.WriteLine("0) Back");
                Console.Write("Choose an option: ");

                string choice = (Console.ReadLine() ?? "").Trim();

                if (choice == "0" || string.IsNullOrWhiteSpace(choice))
                {
                    return;
                }
                else if (choice == "1")
                {
                    Console.WriteLine("\nSearch by:");
                    Console.WriteLine("1) ID");
                    Console.WriteLine("2) Name");
                    Console.WriteLine("0) Cancel");
                    Console.Write("Choose an option: ");
                    string searchChoice = (Console.ReadLine() ?? "").Trim();

                    if (searchChoice == "1")
                    {
                        Console.Write("Enter ID: ");
                        string idInput = (Console.ReadLine() ?? "").Trim();

                        if (int.TryParse(idInput, out int targetId))
                        {
                            int index = LinearSearchById(roster, targetId);
                            if (index != -1)
                            {
                                roster[index].DisplayDetails();
                            }
                            else
                            {
                                Console.WriteLine($"No character found with ID {targetId}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID format.");
                        }

                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                    else if (searchChoice == "2")
                    {
                        Console.Write("Enter Name: ");
                        string nameInput = (Console.ReadLine() ?? "").Trim();

                        if (string.IsNullOrWhiteSpace(nameInput))
                        {
                            Console.WriteLine("Character name cannot be blank.");
                        }
                        else
                        {
                            int index = LinearSearchByName(roster, nameInput);
                            if (index != -1)
                            {
                                roster[index].DisplayDetails();
                            }
                            else
                            {
                                Console.WriteLine($"No character found with name '{nameInput}'.");
                            }
                        }

                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                    else if (searchChoice != "0" && !string.IsNullOrWhiteSpace(searchChoice))
                    {
                        Console.WriteLine("Invalid search option. Press any key to try again...");
                        Console.ReadKey();
                    }
                }
                else if (choice == "2")
                {
                    Console.WriteLine("\nSort by:");
                    Console.WriteLine("1) Attack Power");
                    Console.WriteLine("2) Total HP");
                    Console.WriteLine("3) Defence Power");
                    Console.WriteLine("4) Name");
                    Console.WriteLine("0) Cancel");
                    Console.Write("Choose an option: ");
                    string sortChoice = (Console.ReadLine() ?? "").Trim();

                    if (sortChoice == "1")
                    {
                        BubbleSortByAttackPower(roster);
                    }
                    else if (sortChoice == "2")
                    {
                        BubbleSortByMaxHealth(roster);
                    }
                    else if (sortChoice == "3")
                    {
                        BubbleSortByDefencePower(roster);
                    }
                    else if (sortChoice == "4")
                    {
                        BubbleSortByName(roster);
                    }
                    else if (sortChoice != "0" && !string.IsNullOrWhiteSpace(sortChoice))
                    {
                        Console.WriteLine("Invalid sort option. Press any key to try again...");
                        Console.ReadKey();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid selection. Press any key to try again...");
                    Console.ReadKey();
                }
            }
        }
    }
}