using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Manages the turn-based 1v1 battle between a player character and an enemy.
    /// </summary>
    internal class BattleManager
    {
        /// <summary>
        /// Starts and executes a turn-based battle loop until victory, defeat, or exit.
        /// </summary>
        public void StartBattle(Character player, Character enemy)
        {
            player.ResetSpecialAbility();
            enemy.ResetSpecialAbility();
            enemy.Health = enemy.MaxHealth;

            Console.WriteLine($"\n=== BATTLE START ===");
            Console.WriteLine($"{player.Name} vs. {enemy.Name}!");
            Logger.GetInstance().Log($"Battle started: {player.Name} vs {enemy.Name}");

            // Updated battle loop condition to use IsAlive instead of Health > 0
            while (player.IsAlive && enemy.IsAlive)
            {
                int normalDamage = player.CalculateNormalDamage(enemy);
                int specialDamage = player.CalculateSpecialDamage(enemy);
                string specialUses = player.SpecialAbilityUsed ? "(0/1)" : "(1/1)";

                Console.WriteLine("\n--------------------------------------------------------------------");
                Console.WriteLine(player);
                Console.WriteLine(enemy);
                Console.WriteLine("--------------------------------------------------------------------");
                Console.WriteLine("Choose your action:");

                string normalNamePadded = player.NormalAttackName.PadRight(15);
                string specialNamePadded = player.SpecialAbilityName.PadRight(15);

                string normalDmgText = $"{normalDamage} dmg".PadRight(8);
                string specialDmgText = $"{specialDamage} dmg".PadRight(8);

                string normalTypeText = $"[{player.NormalDamageType,-7}]";
                string specialTypeText = $"[{player.SpecialDamageType,-7}]";

                ConsoleColor normalColor = Character.GetDamageColor(player.NormalDamageType);
                ConsoleColor specialColor = Character.GetDamageColor(player.SpecialDamageType);

                // 1) Normal Attack
                Console.Write("1) ");
                Character.WriteColored(normalNamePadded, normalColor);
                Console.Write(" | ");
                Character.WriteColored(normalDmgText, ConsoleColor.Red);
                Console.Write(" | ");
                Character.WriteColored(normalTypeText, normalColor);
                Console.WriteLine(" | (unlimited)");

                // 2) Special Ability
                Console.Write("2) ");
                Character.WriteColored(specialNamePadded, specialColor);
                Console.Write(" | ");
                Character.WriteColored(specialDmgText, ConsoleColor.Red);
                Console.Write(" | ");
                Character.WriteColored(specialTypeText, specialColor);
                Console.WriteLine($" | {specialUses}");

                // Only displays if the character implements IHealable
                if (player is IHealable healer)
                {
                    Console.WriteLine($"3) {healer.HealAbilityName} (+20 hp)");
                    Console.WriteLine("4) Quit Battle");
                }
                else
                {
                    Console.WriteLine("3) Quit Battle");
                }

                Console.Write("Choice: ");

                string input = Console.ReadLine();
                Console.WriteLine();

                Console.WriteLine("\n[Player Turn]");
                switch (input)
                {
                    case "1":
                        player.PerformNormalAttack(enemy);
                        Logger.GetInstance().Log($"{player.Name} used {player.NormalAttackName} on {enemy.Name} (Enemy HP: {enemy.Health})");
                        break;

                    case "2":
                        if (player.SpecialAbilityUsed)
                        {
                            Console.WriteLine($"{player.Name} has already used {player.SpecialAbilityName} this battle! Choose another action.");
                            continue;
                        }

                        player.UseSpecialAbility(enemy);
                        Logger.GetInstance().Log($"{player.Name} used {player.SpecialAbilityName} on {enemy.Name} (Enemy HP: {enemy.Health})");
                        break;

                    // Checks if player is IHealable when "3" is pressed
                    case "3":
                        if (player is IHealable activeHealer)
                        {
                            activeHealer.Heal(20);
                            Logger.GetInstance().Log($"{player.Name} used {activeHealer.HealAbilityName} and healed for 20 HP (Current HP: {player.Health})");
                        }
                        else
                        {
                            Console.WriteLine("You fled from the battle!");
                            Logger.GetInstance().Log($"{player.Name} fled from battle against {enemy.Name}");
                            return;
                        }
                        break;

                    case "4":
                        if (player is IHealable)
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

                // Updated check if enemy is defeated uses IsAlive property instead of Health > 0
                if (!enemy.IsAlive)
                {
                    Console.WriteLine($"\nVictory! {enemy.Name} has been defeated!");
                    Logger.GetInstance().Log($"Victory! {player.Name} defeated {enemy.Name}");
                    break;
                }

                // Enemy's turn to attack
                Console.WriteLine($"\n[Enemy Turn]");
                if (!enemy.SpecialAbilityUsed)
                {
                    enemy.UseSpecialAbility(player);
                    Logger.GetInstance().Log($"{enemy.Name} used {enemy.SpecialAbilityName} on {player.Name} (Player HP: {player.Health})");
                }
                else
                {
                    enemy.PerformNormalAttack(player);
                    Logger.GetInstance().Log($"{enemy.Name} attacked {player.Name} (Player HP: {player.Health})");
                }

                // Updated check if player is defeated uses IsAlive property instead of Health > 0
                if (!player.IsAlive)
                {
                    Console.WriteLine($"\nDefeat! {player.Name} has fallen in battle...");
                    Logger.GetInstance().Log($"Defeat! {player.Name} was defeated by {enemy.Name}");
                    break;
                }
            }

            // Award XP after the battle loop ends if the hero won
            if (player.IsAlive && !enemy.IsAlive)
            {
                int xpReward = enemy.MaxHealth; // Goblin = 60, Skeleton = 85, Dragon = 135
                player.GainExperience(xpReward);
                Logger.GetInstance().Log($"{player.Name} gained {xpReward} XP (Lv.{player.Level}, {player.Experience}/{player.ExperienceToNextLevel} XP)");

                // Restore HP after victory so the hero is ready for the next fight
                player.Health = player.MaxHealth;
                Console.WriteLine($"{player.Name} recovered to full health ({player.Health}/{player.MaxHealth} HP) after the victory.");
            }
        }
    }
}