using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Handles turn-based 1v1 combat between a player hero and an enemy, including actions, cooldowns, gear effects, logging, and victory rewards.
    /// </summary>
    public class BattleManager
    {
        private static readonly Random rng = new Random();
        private static readonly ShopManager shopManager = new ShopManager();

        /// <summary>
        /// Starts the turn-based battle loop until victory, defeat, or exit.
        /// </summary>
        public void StartBattle(Character player, Character enemy)
        {
            try
            {
                if (player == null || enemy == null)
                {
                    throw new GameException.InvalidBattleActionException("Both player and enemy must be valid characters to start a battle.");
                }

                ResetBattleState(player, enemy);

                // Battle loop uses IsAlive instead of Health > 0
                while (player.IsAlive && enemy.IsAlive)
                {
                    // Per-turn passive healing from equipped gear (e.g. Mighty Ring / Majestic Ring)
                    player.ApplyTurnStartGearHeal();

                    int normalMin = player.NormalDiceCount + player.NormalDiceBonus;
                    int normalMax = (player.NormalDiceCount * player.NormalDiceSides) + player.NormalDiceBonus;
                    string normalDice = $"{normalMin}~{normalMax}";

                    int specialMin = player.SpecialDiceCount + player.SpecialDiceBonus;
                    int specialMax = (player.SpecialDiceCount * player.SpecialDiceSides) + player.SpecialDiceBonus;
                    string specialDice = $"{specialMin}~{specialMax}";

                    int levelHealBonus = (player.Level - 1) * 4;
                    int healMin = player.HealDiceCount + player.HealDiceBonus + levelHealBonus;
                    int healMax = (player.HealDiceCount * player.HealDiceSides) + player.HealDiceBonus + levelHealBonus;
                    string healRangeText = $"{healMin}~{healMax}";

                    string specialUses = "[Ready]";
                    if (player.IsSpecialOnCooldown)
                    {
                        specialUses = $"[CD: {player.SpecialCooldownRemaining}t]";
                    }

                    string defendStatus = player.IsDefending ? "[Active]" : "[unlimited]";

                    Console.WriteLine("\n-----------------------------------------------------------------------");
                    Console.WriteLine(player);
                    Console.WriteLine(enemy);
                    Console.WriteLine("-----------------------------------------------------------------------");
                    Console.WriteLine("Choose your action:");

                    PrintActionRow(1, player.NormalAttackName, normalDice, player.NormalDamageType, "[unlimited]");
                    PrintActionRow(2, player.SpecialAttackName, specialDice, player.SpecialDamageType, specialUses);
                    PrintDefendRow(3, player.DefendAbilityName, player.DefendDamageType, defendStatus);

                    // Only displays if the character can heal
                    if (player.CanHeal)
                    {
                        string healUses = player.HealUsed ? "[0/1]" : "[1/1]";
                        PrintHealRow(4, player.HealAbilityName, healRangeText, healUses);
                        Console.WriteLine("5) Quit Battle");
                    }
                    else
                    {
                        Console.WriteLine("4) Quit Battle");
                    }

                    Console.Write("Choice: ");

                    string input = Console.ReadLine();
                    Console.WriteLine();

                    Console.WriteLine("\n[Player Turn]");
                    bool endedTurn = true;

                    switch (input)
                    {
                        case "1":
                            player.UseNormalAttack(enemy);
                            Logger.GetInstance().Log($"{player.Name} used {player.NormalAttackName} on {enemy.Name} (Enemy HP: {enemy.Health})");
                            break;

                        case "2":
                            if (player.IsSpecialOnCooldown)
                            {
                                Console.Write($"{player.Name}'s {player.SpecialAttackName} is on cooldown ");
                                Character.WriteColored($"[CD: {player.SpecialCooldownRemaining}t]", ConsoleColor.DarkYellow);
                                Console.WriteLine("! Choose another action.");
                                endedTurn = false;
                                break;
                            }

                            player.UseSpecialAttack(enemy);
                            Logger.GetInstance().Log($"{player.Name} used {player.SpecialAttackName} on {enemy.Name} (Enemy HP: {enemy.Health})");
                            break;

                        case "3":
                            player.IsDefending = true;
                            Console.Write($"{player.Name} prepares ");
                            Character.WriteColored(player.DefendAbilityName, Character.GetDamageColor(player.DefendDamageType));
                            Console.WriteLine(" (75% chance to block all damage; 50% shield if it fails)!");
                            Logger.GetInstance().Log($"{player.Name} activated {player.DefendAbilityName} (75% full block / 50% shield on fail)");
                            break;

                        // Checks if player can heal when "4" is pressed
                        case "4":
                            if (player.CanHeal)
                            {
                                if (player.HealUsed)
                                {
                                    Console.Write($"{player.Name} has already used {player.HealAbilityName} this battle ");
                                    Character.WriteColored("[0/1]", ConsoleColor.DarkGray);
                                    Console.WriteLine("! Choose another action.");
                                    endedTurn = false;
                                    break;
                                }

                                int rolledHeal = player.CalculateHealAmount();
                                player.Heal(rolledHeal);
                                Logger.GetInstance().Log($"{player.Name} used {player.HealAbilityName} and healed for {rolledHeal} HP (Current HP: {player.Health}/{player.MaxHealth})");
                            }
                            else
                            {
                                Console.WriteLine("You fled from the battle!");
                                Logger.GetInstance().Log($"{player.Name} fled from battle against {enemy.Name}");
                                return;
                            }
                            break;

                        case "5":
                            if (player.CanHeal)
                            {
                                Console.WriteLine("You fled from the battle!");
                                Logger.GetInstance().Log($"{player.Name} fled from battle against {enemy.Name}");
                                return;
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice. You hesitated and lost your turn!");
                            }
                            break;

                        default:
                            Console.WriteLine("Invalid choice. You hesitated and lost your turn!");
                            break;
                    }

                    if (!endedTurn)
                    {
                        continue;
                    }

                    // Check if enemy is defeated using IsAlive
                    if (!enemy.IsAlive)
                    {
                        Console.Write("\n");
                        Character.WriteColored("[Victory]", ConsoleColor.Green);
                        Console.WriteLine($" {enemy.Name} has been defeated!");
                        Logger.GetInstance().Log($"Victory! {player.Name} defeated {enemy.Name}");
                        break;
                    }

                    HandleEnemyTurn(player, enemy);

                    // Check if player is defeated using IsAlive
                    if (!player.IsAlive)
                    {
                        Console.Write("\n");
                        Character.WriteColored("[Defeat]", ConsoleColor.Red);
                        Console.WriteLine($" {player.Name} has fallen in battle...");
                        Logger.GetInstance().Log($"Defeat! {player.Name} was defeated by {enemy.Name}");
                        break;
                    }

                    // Ticks cooldowns once per completed round
                    player.TickSpecialCooldown();
                    enemy.TickSpecialCooldown();
                }

                // Awards XP, Gold, and possible gear drop after the battle loop ends if the hero won
                if (player.IsAlive && !enemy.IsAlive)
                {
                    HandleVictoryRewards(player, enemy);
                }
            }
            catch (GameException.InvalidBattleActionException ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
                Logger.GetInstance().Log($"InvalidBattleActionException: {ex.Message}");
            }
        }

        /// <summary>
        /// Resets defensive state, special ability cooldowns, enemy health, then logs the start of the battle.
        /// </summary>
        private static void ResetBattleState(Character player, Character enemy)
        {
            player.ResetSpecialAbility();
            player.ResetDefendCooldown();
            player.ResetHeal();

            enemy.ResetSpecialAbility();
            enemy.ResetDefendCooldown();
            enemy.Health = enemy.MaxHealth;

            Console.WriteLine("\n=== BATTLE START ===");
            Console.WriteLine($"{player.Name} vs. {enemy.Name}!");
            Logger.GetInstance().Log($"Battle started: {player.Name} vs {enemy.Name}");
        }

        /// <summary>
        /// Simple AI for the enemy's turn, handling attacks and logging damage.
        /// </summary>
        private static void HandleEnemyTurn(Character player, Character enemy)
        {
            Console.WriteLine("\n[Enemy Turn]");
            int hpBefore = player.Health;
            string damageType;

            if (!enemy.IsSpecialOnCooldown)
            {
                damageType = enemy.SpecialDamageType;
                enemy.UseSpecialAttack(player);
            }
            else
            {
                damageType = enemy.NormalDamageType;
                enemy.UseNormalAttack(player);
            }

            int actualDamageTaken = hpBefore - player.Health;
            string outcomeNote = string.IsNullOrEmpty(player.LastDefendOutcome)
                ? ""
                : $" [{player.LastDefendOutcome}]";

            Logger.GetInstance().Log($"{enemy.Name} attacked {player.Name} (took {actualDamageTaken} {damageType} damage{outcomeNote}, Player HP: {player.Health})");
        }

        /// <summary>
        /// Awards XP, Gold, and occasional gear drops after a victory.
        /// </summary>
        private static void HandleVictoryRewards(Character player, Character enemy)
        {
            int xpReward = enemy.Level * 25; // Lv.1 = 25 XP, Lv.3 = 75 XP, Lv.5 = 125 XP, Lv.7 = 175 XP
            player.GainExperience(xpReward);

            int goldReward = enemy.Level * 20;
            player.Gold += goldReward;

            Console.Write("Rewards: ");
            Character.WriteColored($"[+{xpReward} XP]", ConsoleColor.Cyan);
            Console.Write(" ");
            Character.WriteColored($"[+{goldReward}g]", ConsoleColor.Yellow);
            Console.WriteLine($" (Total Gold: {player.Gold}g)");

            Logger.GetInstance().Log($"{player.Name} gained {xpReward} XP (Lv.{player.Level}, {player.Experience}/{player.ExperienceToNextLevel} XP) and {goldReward}g (Total Gold: {player.Gold}g)");

            TryRollGearDrop(player, enemy);
        }

        /// <summary>
        /// Rolls a chance for an enemy to drop gear matching its tier:
        /// Lv.1 -> Common, Lv.3 -> Rare, Lv.5 -> Epic, Dragon -> Legendary.
        /// Mythical gear is exclusive to the Item Shop.
        /// </summary>
        private static void TryRollGearDrop(Character player, Character enemy)
        {
            string targetRarity = GetDropRarityForEnemy(enemy);
            if (string.IsNullOrEmpty(targetRarity))
            {
                return;
            }

            List<GearItem> catalog = shopManager.GetCatalog();
            List<GearItem> eligiblePool = new List<GearItem>();

            foreach (GearItem item in catalog)
            {
                if (string.Equals(item.Rarity, targetRarity, StringComparison.OrdinalIgnoreCase))
                {
                    eligiblePool.Add(item);
                }
            }

            if (eligiblePool.Count == 0)
            {
                return;
            }

            bool isDragon = !string.IsNullOrEmpty(enemy.Name) &&
                            enemy.Name.IndexOf("Dragon", StringComparison.OrdinalIgnoreCase) >= 0;
            int dropChance = isDragon ? 50 : (enemy.Level >= 5 ? 35 : (enemy.Level >= 3 ? 25 : 20));
            int roll = rng.Next(1, 101);

            if (roll > dropChance)
            {
                return;
            }

            GearItem dropped = eligiblePool[rng.Next(eligiblePool.Count)];
            ConsoleColor dropColor = dropped.GetRarityColor();

            bool alreadyOwned = false;
            foreach (GearItem owned in player.OwnedGear)
            {
                if (owned.Id == dropped.Id)
                {
                    alreadyOwned = true;
                    break;
                }
            }

            if (!alreadyOwned)
            {
                player.OwnedGear.Add(dropped);
                Character.WriteColored("[GEAR DROP] ", dropColor);
                Character.WriteColored($"[{dropped.Rarity}] {dropped.Name}", dropColor);
                Console.WriteLine($" ({dropped.Slot} - {dropped.GetStatSummary()}) added to {player.Name}'s bag!");
                Logger.GetInstance().Log($"{enemy.Name} dropped gear: {dropped.Name} for {player.Name}");
            }
            else
            {
                int bonusGold = Math.Max(10, dropped.Cost / 4);
                player.Gold += bonusGold;
                Console.Write("Duplicate drop (");
                Character.WriteColored(dropped.Name, dropColor);
                Console.Write(") converted into ");
                Character.WriteColored($"[+{bonusGold}g]", ConsoleColor.Yellow);
                Console.WriteLine($"! (Total Gold: {player.Gold}g)");
                Logger.GetInstance().Log($"Duplicate drop {dropped.Name} converted into {bonusGold}g for {player.Name}");
            }
        }

        private static string GetDropRarityForEnemy(Character enemy)
        {
            if (enemy == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(enemy.Name) &&
                enemy.Name.IndexOf("Dragon", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Legendary";
            }

            switch (enemy.Level)
            {
                case 1:
                    return "Common";
                case 3:
                    return "Rare";
                case 5:
                    return "Epic";
                default:
                    return null;
            }
        }

        /// <summary>
        /// Prints a color-coded attack option row in the battle action menu based on damage type.
        /// </summary>
        private static void PrintActionRow(
            int optionNumber,
            string abilityName,
            string damageText,
            string damageType,
            string usesText)
        {
            string namePadded = abilityName.PadRight(15);
            string dmgText = damageText.PadRight(9);
            string typeText = $"[{damageType,-7}]";
            ConsoleColor color = Character.GetDamageColor(damageType);

            Console.Write($"{optionNumber}) ");
            Character.WriteColored(namePadded, color);
            Console.Write(" | ");
            Character.WriteColored(dmgText, color);
            Console.Write(" | ");
            Character.WriteColored(typeText, color);
            Console.WriteLine($" | {usesText}");
        }

        /// <summary>
        /// Prints a shield/defend option row in the battle action menu with the ability name colored by defend damage type.
        /// </summary>
        private static void PrintDefendRow(
            int optionNumber,
            string abilityName,
            string defendDamageType,
            string statusText)
        {
            string namePadded = abilityName.PadRight(15);
            string shieldText = "75% block".PadRight(9);
            string tagText = $"[{"shield",-7}]";
            ConsoleColor abilityColor = Character.GetDamageColor(defendDamageType);

            Console.Write($"{optionNumber}) ");
            Character.WriteColored(namePadded, abilityColor);
            Console.Write(" | ");
            Character.WriteColored(shieldText, ConsoleColor.Cyan);
            Console.Write(" | ");
            Character.WriteColored(tagText, ConsoleColor.Cyan);
            Console.WriteLine($" | {statusText}");
        }

        /// <summary>
        /// Prints a green-highlighted healing option row in the battle action menu.
        /// </summary>
        private static void PrintHealRow(
            int optionNumber,
            string abilityName,
            string healText,
            string usesText)
        {
            string namePadded = abilityName.PadRight(15);
            string healPadded = healText.PadRight(9);
            string tagText = $"[{"heal",-7}]";

            Console.Write($"{optionNumber}) ");
            Character.WriteColored(namePadded, ConsoleColor.Green);
            Console.Write(" | ");
            Character.WriteColored(healPadded, ConsoleColor.Green);
            Console.Write(" | ");
            Character.WriteColored(tagText, ConsoleColor.Green);
            Console.WriteLine($" | {usesText}");
        }
    }
}