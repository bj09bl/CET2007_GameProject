using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CET2007_GameProject.GameException;

namespace CET2007_GameProject
{
    /// <summary>
    /// Entry point for the console game, containing the main menu, gameplay hub, shop, inventory, and save actions.
    /// </summary>
    internal class Program
    {
        private const int HubInnerWidth = 70;
        private const int InventoryInnerWidth = 88;

        /// <summary>
        /// Runs the main application loop until the user chooses to exit.
        /// </summary>
        static void Main(string[] args)
        {
            GameManager gameManager = new GameManager();
            BattleManager battleManager = new BattleManager();
            ShopManager shopManager = new ShopManager();
            FileManager fileManager = new FileManager();
            bool running = true;

            while (running)
            {
                Console.Clear();
                string divider = new string('-', HubInnerWidth);

                DrawBoxHeader("MAIN MENU", HubInnerWidth);

                Console.WriteLine("  [Play]");
                Console.WriteLine("    1) Start Game        - Enter the hub (Battle, Shop, Inventory, Rest)");
                Console.WriteLine();
                Console.WriteLine("  [Save Data]");
                Console.WriteLine("    2) View Save         - Inspect saved hero data in roster.json");
                Console.WriteLine("    3) Delete Save       - Remove saved progress and reset heroes");
                Console.WriteLine();
                Console.Write("    ");
                Character.WriteColored("0) Exit\n", ConsoleColor.DarkGray);
                Console.WriteLine("+" + divider + "+");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowStartGameHub(gameManager, battleManager, shopManager, fileManager);
                        break;

                    case "2":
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

                    case "3":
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

        private static string CenterText(string text, int width)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new string(' ', width);
            }

            if (text.Length >= width)
            {
                return text.Substring(0, width);
            }

            int leftPad = (width - text.Length) / 2;
            return text.PadLeft(leftPad + text.Length).PadRight(width);
        }

        private static void DrawBoxHeader(string title, int innerWidth)
        {
            string border = new string('=', innerWidth);
            string centeredTitle = CenterText(title, innerWidth);

            Character.WriteColored("+" + border + "+\n", ConsoleColor.Cyan);
            Console.Write("|");
            Character.WriteColored(centeredTitle, ConsoleColor.Yellow);
            Console.WriteLine("|");
            Character.WriteColored("+" + border + "+\n", ConsoleColor.Cyan);
        }

        private static void DrawGameHubHeader(Character activeHero)
        {
            Console.Clear();
            string divider = new string('-', HubInnerWidth);

            DrawBoxHeader("GAME HUB", HubInnerWidth);

            Console.Write("  Hero : ");
            Character.WriteColored($"{activeHero.Name} (Lv.{activeHero.Level})", ConsoleColor.White);
            Console.Write("   |   HP: ");
            ConsoleColor hpColor = activeHero.Health >= activeHero.MaxHealth ? ConsoleColor.Green : ConsoleColor.DarkYellow;
            Character.WriteColored($"{activeHero.Health}/{activeHero.MaxHealth}", hpColor);
            Console.Write("   |   Gold: ");
            Character.WriteColored($"{activeHero.Gold}g", ConsoleColor.Yellow);
            Console.WriteLine();

            Console.Write("  Gear : Neck: ");
            WriteEquippedGearName(activeHero.EquippedNecklace);
            Console.Write("  |  Bracelet: ");
            WriteEquippedGearName(activeHero.EquippedBracelet);
            Console.Write("  |  Ring: ");
            WriteEquippedGearName(activeHero.EquippedRing);
            Console.WriteLine();

            Console.WriteLine("+" + divider + "+");
        }

        private static void WriteEquippedGearName(GearItem item)
        {
            if (item == null)
            {
                Character.WriteColored("None", ConsoleColor.DarkGray);
                return;
            }

            Character.WriteColored(item.Name, item.GetRarityColor());
        }

        /// <summary>
        /// Selects a hero and enters the central gameplay hub (Battle, Shop, Inventory, Rest, Encyclopedia).
        /// </summary>
        private static void ShowStartGameHub(
            GameManager gameManager,
            BattleManager battleManager,
            ShopManager shopManager,
            FileManager fileManager)
        {
            Character activeHero = ChooseHero(gameManager);
            if (activeHero == null)
            {
                PauseForMenu();
                return;
            }

            while (true)
            {
                DrawGameHubHeader(activeHero);
                Console.WriteLine("  [Actions]");
                Console.WriteLine("    1) Battle          - Fight enemies for XP, Gold & gear drops");
                Console.WriteLine("    2) Item Shop       - Buy Necklaces, Bracelets & Rings");
                Console.WriteLine("    3) Inventory       - View gold & equip/unequip owned gear");
                Console.WriteLine("    4) Rest            - Restore HP & reset battle cooldowns");
                Console.WriteLine();
                Console.WriteLine("  [Info & Navigation]");
                Console.WriteLine("    5) Encyclopedia    - View Character & Enemy rosters");
                Console.WriteLine("    6) Switch Hero     - Choose a different hero");
                Console.Write("    ");
                Character.WriteColored("0) Back to Main Menu\n", ConsoleColor.DarkGray);
                Console.WriteLine("+" + new string('-', HubInnerWidth) + "+");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        RunBattleFlow(gameManager, battleManager, fileManager, activeHero);
                        break;

                    case "2":
                        shopManager.OpenShop(activeHero, () => fileManager.SaveRoster(gameManager.HeroRoster));
                        break;

                    case "3":
                        ShowInventoryMenu(activeHero, () => fileManager.SaveRoster(gameManager.HeroRoster));
                        break;

                    case "4":
                        activeHero.Health = activeHero.MaxHealth;
                        activeHero.ResetHeal();
                        activeHero.ResetSpecialAbility();
                        activeHero.ResetDefendCooldown();
                        Console.WriteLine($"{activeHero.Name} rested and recovered to full health ({activeHero.Health}/{activeHero.MaxHealth} HP).");
                        PauseForMenu();
                        break;

                    case "5":
                        ShowEncyclopediaMenu(gameManager);
                        break;

                    case "6":
                        Character nextHero = ChooseHero(gameManager);
                        if (nextHero != null)
                        {
                            activeHero = nextHero;
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static Character ChooseHero(GameManager gameManager)
        {
            try
            {
                Console.WriteLine("Choose your hero:");
                for (int i = 0; i < gameManager.HeroRoster.Count; i++)
                {
                    Character hero = gameManager.HeroRoster[i];
                    Console.Write($"{i + 1}) {hero.Name,-16} (Lv.{hero.Level} | HP: {hero.Health}/{hero.MaxHealth} | {hero.Gold}g)");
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
                    Console.WriteLine("—cannot enter action without resting or reviving.");
                    return null;
                }

                return selectedHero;
            }
            catch (InvalidCharacterSelectionException ex)
            {
                Console.WriteLine($"\n[Selection Error]: {ex.Message} (Attempted Index: {ex.AttemptedIndex})");
                return null;
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"\n[Format Error]: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Unexpected Error]: {ex.Message}");
                return null;
            }
        }

        private static void RunBattleFlow(
            GameManager gameManager,
            BattleManager battleManager,
            FileManager fileManager,
            Character selectedHero)
        {
            try
            {
                if (!selectedHero.IsAlive || selectedHero.Health <= 0)
                {
                    Console.WriteLine($"{selectedHero.Name} has 0 HP. Use Rest in the hub first.");
                    PauseForMenu();
                    return;
                }

                Console.WriteLine("Choose your opponent:");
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

                battleManager.StartBattle(selectedHero, selectedEnemy);

                if (selectedHero.IsAlive && !selectedEnemy.IsAlive)
                {
                    fileManager.SaveRoster(gameManager.HeroRoster);
                    Console.WriteLine("Progress auto-saved to roster.json.");
                }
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
                PauseForMenu();
            }
        }

        private static void ShowInventoryMenu(Character hero, Action onGearChangeAutoSave = null)
        {
            string divider = new string('-', InventoryInnerWidth);

            while (true)
            {
                Console.Clear();
                DrawBoxHeader($"{hero.Name}'S INVENTORY", InventoryInnerWidth);

                Console.Write("  Gold: ");
                Character.WriteColored($"{hero.Gold}g", ConsoleColor.Yellow);
                Console.WriteLine($" | HP: {hero.Health}/{hero.MaxHealth} | Atk: {hero.AttackPower} | Def: {hero.DefencePower}");
                Console.WriteLine("+" + divider + "+");
                Console.WriteLine("  Equipped Slots:");

                PrintEquippedSlotLine("Necklace", hero.EquippedNecklace);
                PrintEquippedSlotLine("Bracelet", hero.EquippedBracelet);
                PrintEquippedSlotLine("Ring    ", hero.EquippedRing);

                Console.WriteLine("+" + divider + "+");
                Console.WriteLine("  Owned Gear (select number to equip/unequip):");

                if (hero.OwnedGear.Count == 0)
                {
                    Console.WriteLine("    (No gear owned yet. Visit the Item Shop or defeat enemies for drops!)");
                }
                else
                {
                    for (int i = 0; i < hero.OwnedGear.Count; i++)
                    {
                        GearItem item = hero.OwnedGear[i];
                        bool isEquipped = hero.GetEquippedItem(item.Slot)?.Id == item.Id;
                        ConsoleColor rarityColor = item.GetRarityColor();
                        string rarityTag = $"[{item.Rarity}]".PadRight(11);
                        string nameCol = item.Name.PadRight(23);
                        string slotCol = item.Slot.PadRight(8);
                        string statsText = item.GetStatSummary();
                        if (statsText.Length > 26)
                        {
                            statsText = statsText.Substring(0, 23) + "...";
                        }
                        string statsCol = statsText.PadRight(26);
                        string tag = isEquipped ? "[EQUIPPED]" : "[BAG]";

                        Console.Write("    ");
                        Console.Write($"{i + 1})".PadRight(4));
                        Character.WriteColored(rarityTag, rarityColor);
                        Console.Write(" ");
                        Character.WriteColored(nameCol, rarityColor);
                        Console.Write(" | ");
                        Console.Write(slotCol);
                        Console.Write(" | ");
                        Console.Write(statsCol);
                        Console.Write(" | ");
                        Character.WriteColored(tag, isEquipped ? ConsoleColor.Green : ConsoleColor.DarkGray);
                        Console.WriteLine();
                    }
                }

                Console.WriteLine("+" + divider + "+");
                Console.Write("    ");
                Character.WriteColored("0) Back to Hub\n", ConsoleColor.DarkGray);
                Console.WriteLine("+" + divider + "+");
                Console.Write("Choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input.");
                    Console.ReadKey();
                    continue;
                }

                if (choice == 0)
                {
                    return;
                }

                if (choice < 1 || choice > hero.OwnedGear.Count)
                {
                    Console.WriteLine("Invalid gear selection.");
                    Console.ReadKey();
                    continue;
                }

                GearItem selected = hero.OwnedGear[choice - 1];
                bool currentlyEquipped = hero.GetEquippedItem(selected.Slot)?.Id == selected.Id;

                if (currentlyEquipped)
                {
                    hero.UnequipGear(selected.Slot);
                    Console.Write("Unequipped ");
                    Character.WriteColored(selected.Name, selected.GetRarityColor());
                    Console.WriteLine(".");
                }
                else
                {
                    hero.EquipGear(selected);
                    Console.Write("Equipped ");
                    Character.WriteColored(selected.Name, selected.GetRarityColor());
                    Console.WriteLine($" in {selected.Slot} slot.");
                }

                onGearChangeAutoSave?.Invoke();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        private static void PrintEquippedSlotLine(string label, GearItem item)
        {
            Console.Write($"    {label}: ");
            if (item == null)
            {
                Character.WriteColored("None\n", ConsoleColor.DarkGray);
                return;
            }

            Character.WriteColored($"[{item.Rarity}] {item.Name}", item.GetRarityColor());
            Console.WriteLine($" ({item.GetStatSummary()})");
        }

        /// <summary>
        /// Displays the Encyclopedia submenu for inspecting heroes and enemies.
        /// </summary>
        private static void ShowEncyclopediaMenu(GameManager gameManager)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Encyclopedia ===");
                Console.WriteLine("1) Character Roster");
                Console.WriteLine("2) Enemy Roster");
                Console.WriteLine("0) Back");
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

                    case "0":
                        return;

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