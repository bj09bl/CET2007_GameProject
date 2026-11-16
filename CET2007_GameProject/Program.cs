using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CET2007_GameProject.GameException;

namespace CET2007_GameProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize our character roster using a List<Character>
            List<Character> heroRoster = new List<Character>
            {
                new Paladin(1, "Paladin"),
                new Rogue(2, "Rogue"),
                new Wizard(3, "Wizard")
            };

            // Initialize our enemy roster using a List<Character>
            List<Character> enemyRoster = new List<Character>
            {
                new Goblin(99, "Goblin Brute"),
                new Skeleton(98, "Skeleton Warrior"),
                new Dragon(97, "Elder Dragon")
            };

            BattleManager battleManager = new BattleManager();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Menu ===");
                Console.WriteLine("1) View Character Roster");
                Console.WriteLine("2) View Enemy Roster");
                Console.WriteLine("3) Start Battle");
                Console.WriteLine("0) Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("=== CHARACTER ROSTER ===");
                        foreach (var character in heroRoster)
                        {
                            Console.WriteLine($"- ID: {character.Id} | {character}");
                        }
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.WriteLine("=== ENEMY ROSTER ===");
                        foreach (var character in enemyRoster)
                        {
                            Console.WriteLine($"- ID: {character.Id} | {character}");
                        }
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;

                    case "3":
                        try
                        {
                            // 1. Choose Hero
                            Console.WriteLine("Choose your hero:");
                            for (int i = 0; i < heroRoster.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}) {heroRoster[i].Name} (HP: {heroRoster[i].Health}, ATK: {heroRoster[i].AttackPower}, DEF: {heroRoster[i].DefencePower})");
                            }
                            Console.Write("Enter hero number: ");

                            if (!int.TryParse(Console.ReadLine(), out int heroIndex))
                            {
                                throw new FormatException("Input must be a valid numeric value.");
                            }

                            if (heroIndex < 1 || heroIndex > heroRoster.Count)
                            {
                                throw new InvalidCharacterSelectionException("Hero selection index is out of range.", heroIndex);
                            }

                            Character selectedHero = heroRoster[heroIndex - 1];

                            // 2. Choose Enemy
                            Console.WriteLine("\nChoose your opponent:");
                            for (int i = 0; i < enemyRoster.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}) {enemyRoster[i].Name} (HP: {enemyRoster[i].Health}, ATK: {enemyRoster[i].AttackPower}, DEF: {enemyRoster[i].DefencePower})");
                            }
                            Console.Write("Enter enemy number: ");

                            if (!int.TryParse(Console.ReadLine(), out int enemyIndex))
                            {
                                throw new FormatException("Input must be a valid numeric value.");
                            }

                            if (enemyIndex < 1 || enemyIndex > enemyRoster.Count)
                            {
                                throw new InvalidCharacterSelectionException("Enemy selection index is out of range.", enemyIndex);
                            }

                            Character selectedEnemy = enemyRoster[enemyIndex - 1];

                            // Start the battle with both selections
                            battleManager.StartBattle(selectedHero, selectedEnemy);
                        }
                        catch (InvalidCharacterSelectionException ex)
                        {
                            Console.WriteLine($"\n[Selection Error]: {ex.Message} (Attempted Index: {ex.AttemptedIndex})");
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine($"\n[Format Error]: {ex.Message}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\n[Unexpected Error]: {ex.Message}");
                        }
                        finally
                        {
                            Console.WriteLine("\nReturning to main menu...");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                        }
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