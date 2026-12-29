using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CET2007_GameProject.GameException;

namespace CET2007_GameProject
{
    /// <summary>
    /// Entry point for the console game, contains the main menu and roster, battle, and save actions.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Runs the main application loop until the user chooses to exit.
        /// </summary>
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
                        gameManager.ViewRosterWithInspect("CHARACTER ROSTER", gameManager.HeroRoster);
                        break;

                    case "2":
                        gameManager.ViewRosterWithInspect("ENEMY ROSTER", gameManager.EnemyRoster);
                        break;

                    case "3":
                        try
                        {
                            // 1. Choose Hero
                            Console.WriteLine("Choose your hero:");
                            for (int i = 0; i < gameManager.HeroRoster.Count; i++)
                            {
                                Character hero = gameManager.HeroRoster[i];
                                Console.Write($"{i + 1}) {hero.Name,-16} (Lv.{hero.Level})");
                                if (!hero.IsAlive)
                                {
                                    Console.Write(" ");
                                    Character.WriteColored("[DEAD]", ConsoleColor.Red);
                                }
                                Console.WriteLine();
                            }
                            Console.Write("Enter hero number: ");

                            if (!int.TryParse(Console.ReadLine(), out int heroIndex))
                            {
                                throw new FormatException("Input must be a valid numeric value.");
                            }

                            if (heroIndex < 1 || heroIndex > gameManager.HeroRoster.Count)
                            {
                                throw new InvalidCharacterSelectionException("Hero selection index is out of range.", heroIndex);
                            }

                            Character selectedHero = gameManager.HeroRoster[heroIndex - 1];

                            if (!selectedHero.IsAlive || selectedHero.Health <= 0)
                            {
                                Console.Write($"\n{selectedHero.Name} has 0 HP and is ");
                                Character.WriteColored("[DEAD]", ConsoleColor.Red);
                                Console.WriteLine("—cannot enter battle.");
                                Console.WriteLine("Press any key to return to menu...");
                                Console.ReadKey();
                                break;
                            }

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
        /// <summary>
        /// Pauses console until a key is pressed.
        /// </summary>
        private static void PauseForMenu()
        {
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }
    }
}