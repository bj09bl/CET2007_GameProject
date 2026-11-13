using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize our character roster using a List<Character>
            List<Character> roster = new List<Character>
            {
                new Paladin(1, "Paladin"),
                new Rogue(2, "Rogue"),
                new Wizard(3, "Wizard")
            };

            BattleManager battleManager = new BattleManager();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Menu ===");
                Console.WriteLine("1) View Character Roster");
                Console.WriteLine("2) Start Battle");
                Console.WriteLine("0) Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("=== CHARACTER ROSTER ===");
                        foreach (var character in roster)
                        {
                            Console.WriteLine($"- ID: {character.Id} | {character}");
                        }
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.WriteLine("Choose your hero:");
                        for (int i = 0; i < roster.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}) {roster[i].Name} ({roster[i].GetType().Name})");
                        }
                        Console.Write("Enter hero number: ");

                        if (int.TryParse(Console.ReadLine(), out int heroIndex) && heroIndex >= 1 && heroIndex <= roster.Count)
                        {
                            Character selectedHero = roster[heroIndex - 1];

                            // Start the battle
                            battleManager.StartBattle(selectedHero);
                        }
                        else
                        {
                            Console.WriteLine("Invalid selection. Returning to menu.");
                        }

                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Exiting application. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}