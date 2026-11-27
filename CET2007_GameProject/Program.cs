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
            GameManager gameManager = new GameManager();
            BattleManager battleManager = new BattleManager();
            FileManager fileManager = new FileManager();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Menu ===");
                Console.WriteLine("1) View Character Roster");
                Console.WriteLine("2) View Enemy Roster");
                Console.WriteLine("3) Start Battle");
                Console.WriteLine("4) Save Hero Roster");
                Console.WriteLine("5) View Saved Hero Roster (JSON)");
                Console.WriteLine("6) Reset / Delete Saved Progress");
                Console.WriteLine("0) Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("=== CHARACTER ROSTER ===");
                        foreach (var character in gameManager.HeroRoster)
                        {
                            Console.WriteLine($"- ID: {character.Id,3} | {character}");
                        }
                        PauseForMenu();
                        break;

                    case "2":
                        Console.WriteLine("=== ENEMY ROSTER ===");
                        foreach (var character in gameManager.EnemyRoster)
                        {
                            Console.WriteLine($"- ID: {character.Id,3} | {character}");
                        }

                        Console.WriteLine("\nSort enemies by:");
                        Console.WriteLine("1) Attack Power");
                        Console.WriteLine("2) Total HP");
                        Console.WriteLine("3) Defence Power");
                        Console.WriteLine("0) Don't sort");
                        Console.Write("Choose an option: ");
                        string sortChoice = Console.ReadLine();

                        if (sortChoice == "1")
                        {
                            gameManager.BubbleSortByAttackPower(gameManager.EnemyRoster);
                            Console.WriteLine("\n=== ENEMY ROSTER (SORTED BY ATK) ===");
                            foreach (var character in gameManager.EnemyRoster)
                            {
                                Console.WriteLine($"- ID: {character.Id,3} | {character}");
                            }
                        }
                        else if (sortChoice == "2")
                        {
                            gameManager.BubbleSortByMaxHealth(gameManager.EnemyRoster);
                            Console.WriteLine("\n=== ENEMY ROSTER (SORTED BY MAX HP) ===");
                            foreach (var character in gameManager.EnemyRoster)
                            {
                                Console.WriteLine($"- ID: {character.Id,3} | {character}");
                            }
                        }
                        else if (sortChoice == "3")
                        {
                            gameManager.BubbleSortByDefencePower(gameManager.EnemyRoster);
                            Console.WriteLine("\n=== ENEMY ROSTER (SORTED BY DEF) ===");
                            foreach (var character in gameManager.EnemyRoster)
                            {
                                Console.WriteLine($"- ID: {character.Id,3} | {character}");
                            }
                        }

                        PauseForMenu();
                        break;

                    case "3":
                        try
                        {
                            // 1. Choose Hero
                            Console.WriteLine("Choose your hero:");
                            for (int i = 0; i < gameManager.HeroRoster.Count; i++)
                            {
                                Character hero = gameManager.HeroRoster[i];
                                Console.WriteLine($"{i + 1}) {hero.Name,-16} (Lv.{hero.Level})");
                            }

                            if (!int.TryParse(Console.ReadLine(), out int heroIndex))
                            {
                                throw new FormatException("Input must be a valid numeric value.");
                            }

                            if (heroIndex < 1 || heroIndex > gameManager.HeroRoster.Count)
                            {
                                throw new InvalidCharacterSelectionException("Hero selection index is out of range.", heroIndex);
                            }

                            Character selectedHero = gameManager.HeroRoster[heroIndex - 1];

                            // 2. Choose Enemy
                            Console.WriteLine("\nChoose your opponent:");
                            for (int i = 0; i < gameManager.EnemyRoster.Count; i++)
                            {
                                Character enemy = gameManager.EnemyRoster[i];
                                Console.WriteLine($"{i + 1,2}) {enemy.Name,-18} (Lv.{enemy.Level})");
                            }
                            Console.Write("Enter enemy number: ");

                            if (!int.TryParse(Console.ReadLine(), out int enemyIndex))
                            {
                                throw new FormatException("Input must be a valid numeric value.");
                            }

                            if (enemyIndex < 1 || enemyIndex > gameManager.EnemyRoster.Count)
                            {
                                throw new InvalidCharacterSelectionException("Enemy selection index is out of range.", enemyIndex);
                            }

                            Character selectedEnemy = gameManager.EnemyRoster[enemyIndex - 1];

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

                    case "4":
                        fileManager.SaveRoster(gameManager.HeroRoster);
                        Console.WriteLine("Hero roster saved to roster.json.");
                        PauseForMenu();
                        break;

                    case "5":
                        List<CharacterSave> savedRoster = fileManager.LoadRoster();
                        Console.WriteLine("=== SAVED HERO ROSTER (JSON) ===");
                        if (savedRoster.Count == 0)
                        {
                            Console.WriteLine("No saved characters found.");
                        }
                        else
                        {
                            foreach (CharacterSave item in savedRoster)
                            {
                                Console.WriteLine($"- {item}");
                            }
                        }
                        PauseForMenu();
                        break;

                    case "6":
                        Console.Write("Are you sure you want to delete saved progress (roster.json)? (y/n): ");
                        string confirm = Console.ReadLine()?.Trim().ToLower();
                        if (confirm == "y")
                        {
                            bool deleted = fileManager.DeleteSavedRoster();
                            if (deleted)
                            {
                                gameManager.ResetHeroRoster();
                                Console.WriteLine("Saved progress deleted (roster.json removed) and hero roster reset.");
                            }
                            else
                            {
                                Console.WriteLine("No saved progress file found to delete.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Reset cancelled.");
                        }
                        PauseForMenu();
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
        private static void PauseForMenu()
        {
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }
    }
}