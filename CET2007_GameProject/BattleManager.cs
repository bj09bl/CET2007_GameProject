using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Handles turn-based 1v1 combat between a player hero and an enemy, including actions, cooldowns, logging, and victory rewards.
    /// </summary>
    public class BattleManager
    {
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

                // Updated battle loop condition to use IsAlive instead of Health > 0
                while (player.IsAlive && enemy.IsAlive)
                {
                    int normalMin = player.NormalDiceCount + player.NormalDiceBonus;
                    int normalMax = (player.NormalDiceCount * player.NormalDiceSides) + player.NormalDiceBonus;
                    string normalDice = $"{normalMin}-{normalMax}";

                    int specialMin = player.SpecialDiceCount + player.SpecialDiceBonus;
                    int specialMax = (player.SpecialDiceCount * player.SpecialDiceSides) + player.SpecialDiceBonus;
                    string specialDice = $"{specialMin}-{specialMax}";

                    int healMin = player.HealDiceCount + player.HealDiceBonus;
                    int healMax = (player.HealDiceCount * player.HealDiceSides) + player.HealDiceBonus;
                    string healRangeText = $"{healMin}-{healMax}";

                    string specialUses = "(Ready)";
                    if (player.IsSpecialOnCooldown)
                    {
                        specialUses = $"(CD: {player.SpecialCooldownRemaining}t)";
                    }

                    string defendStatus = "(Unlimited)";
                    if (player.IsDefending)
                    {
                        defendStatus = "(Active)";
                    }

                    Console.WriteLine("\n-----------------------------------------------------------------------");
                    Console.WriteLine(player);
                    Console.WriteLine(enemy);
                    Console.WriteLine("-----------------------------------------------------------------------");
                    Console.WriteLine("Choose your action:");

                    PrintActionRow(1, player.NormalAttackName, normalDice, player.NormalDamageType, "(unlimited)");
                    PrintActionRow(2, player.SpecialAttackName, specialDice, player.SpecialDamageType, specialUses);
                    PrintDefendRow(3, player.DefendAbilityName, player.DefendDamageType, defendStatus);

                    // Only displays if the character can heal
                    if (player.CanHeal)
                    {
                        string healUses = player.HealUsed ? "(0/1)" : "(1/1)";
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
                    switch (input)
                    {
                        case "1":
                            player.UseNormalAttack(enemy);
                            Logger.GetInstance().Log($"{player.Name} used {player.NormalAttackName} on {enemy.Name} (Enemy HP: {enemy.Health})");
                            break;

                        case "2":
                            if (player.IsSpecialOnCooldown)
                            {
                                Console.WriteLine($"{player.Name}'s {player.SpecialAttackName} is on cooldown ({player.SpecialCooldownRemaining} turn(s) left)! Choose another action.");
                                continue;
                            }

                            player.UseSpecialAttack(enemy);
                            Logger.GetInstance().Log($"{player.Name} used {player.SpecialAttackName} on {enemy.Name} (Enemy HP: {enemy.Health})");
                            break;

                        case "3":
                            player.IsDefending = true;
                            Console.Write($"{player.Name} prepares ");
                            Character.WriteColored(player.DefendAbilityName, Character.GetDamageColor(player.DefendDamageType));
                            Console.WriteLine(", reducing incoming damage from the next attack by 75%!");
                            Logger.GetInstance().Log($"{player.Name} activated {player.DefendAbilityName} (75% incoming damage reduction)");
                            break;

                        // Checks if player can heal when "4" is pressed
                        case "4":
                            if (player.CanHeal)
                            {
                                if (player.HealUsed)
                                {
                                    Console.WriteLine($"{player.Name} has already used {player.HealAbilityName} this battle! Choose another action.");
                                    continue;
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

                    // Updated check if enemy is defeated uses IsAlive instead of Health > 0
                    if (!enemy.IsAlive)
                    {
                        Console.WriteLine($"\nVictory! {enemy.Name} has been defeated!");
                        Logger.GetInstance().Log($"Victory! {player.Name} defeated {enemy.Name}");
                        break;
                    }

                    HandleEnemyTurn(player, enemy);

                    // Updated check if player is defeated uses IsAlive instead of Health > 0
                    if (!player.IsAlive)
                    {
                        Console.WriteLine($"\nDefeat! {player.Name} has fallen in battle...");
                        Logger.GetInstance().Log($"Defeat! {player.Name} was defeated by {enemy.Name}");
                        break;
                    }

                    // Ticks cooldowns once per completed round
                    player.TickSpecialCooldown();
                    enemy.TickSpecialCooldown();
                }

                // Awards XP after the battle loop ends if the hero won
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
            player.IsDefending = false;
            player.ResetHeal();

            enemy.ResetSpecialAbility();
            enemy.IsDefending = false;
            enemy.Health = enemy.MaxHealth;

            Console.WriteLine($"\n=== BATTLE START ===");
            Console.WriteLine($"{player.Name} vs. {enemy.Name}!");
            Logger.GetInstance().Log($"Battle started: {player.Name} vs {enemy.Name}");
        }

        /// <summary>
        /// Simple AI for the enemy's turn, handling attacks and logging damage.
        /// </summary>
        private static void HandleEnemyTurn(Character player, Character enemy)
        {
            Console.WriteLine($"\n[Enemy Turn]");
            int hpBefore = player.Health;
            bool wasDefending = player.IsDefending;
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

            int incomingDamage = enemy.LastAttackRolledDamage;
            int actualDamageTaken = hpBefore - player.Health;

            if (wasDefending && !enemy.LastAttackMissed)
            {
                int reducedBy = Math.Max(0, incomingDamage - actualDamageTaken);

                Console.Write($"{player.Name}'s ");
                Character.WriteColored(player.DefendAbilityName, Character.GetDamageColor(player.DefendDamageType));
                Console.Write($" reduced the damage by {reducedBy} for ");
                Character.WriteColored($"{actualDamageTaken} {damageType} damage", Character.GetDamageColor(damageType));
                Console.WriteLine(" instead!");
                Logger.GetInstance().Log($"{player.DefendAbilityName} reduced incoming damage by {reducedBy} (took {actualDamageTaken} {damageType} damage, Player HP: {player.Health})");
            }
            else
            {
                Logger.GetInstance().Log($"{enemy.Name} attacked {player.Name} (took {actualDamageTaken} {damageType} damage, Player HP: {player.Health})");
            }
        }

        /// <summary>
        /// Awards and logs XP, and restores the winning hero to full health after a victory.
        /// </summary>
        private static void HandleVictoryRewards(Character player, Character enemy)
        {
            int xpReward = enemy.MaxHealth; // xp reward is equal to the enemy's max health
            player.GainExperience(xpReward);
            Logger.GetInstance().Log($"{player.Name} gained {xpReward} XP (Lv.{player.Level}, {player.Experience}/{player.ExperienceToNextLevel} XP)");

            // Restore HP after victory so the hero is ready for the next fight
            player.Health = player.MaxHealth;
            Console.WriteLine($"{player.Name} recovered to full health ({player.Health}/{player.MaxHealth} HP) after the victory.");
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
            string dmgText = damageText.PadRight(8);
            string typeText = $"[{damageType,-7}]";
            ConsoleColor color = Character.GetDamageColor(damageType);

            Console.Write($"{optionNumber}) ");
            Character.WriteColored(namePadded, color);
            Console.Write(" | ");
            Character.WriteColored(dmgText, ConsoleColor.Red);
            Console.Write(" | ");
            Character.WriteColored(typeText, color);
            Console.WriteLine($" | {usesText}");
        }

        /// <summary>
        /// Prints a defend option row in the battle action menu with the ability name colored by defend damage type.
        /// </summary>
        private static void PrintDefendRow(
            int optionNumber,
            string abilityName,
            string defendDamageType,
            string statusText)
        {
            string namePadded = abilityName.PadRight(15);
            string guardText = "-75% dmg".PadRight(8);
            string tagText = $"[{"guard",-7}]";
            ConsoleColor abilityColor = Character.GetDamageColor(defendDamageType);

            Console.Write($"{optionNumber}) ");
            Character.WriteColored(namePadded, abilityColor);
            Console.Write(" | ");
            Character.WriteColored(guardText, ConsoleColor.Cyan);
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
            string healPadded = healText.PadRight(8);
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