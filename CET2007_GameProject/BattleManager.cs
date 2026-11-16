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
            Console.WriteLine($"\n=== BATTLE START ===");
            Console.WriteLine($"You ({player.Name}) vs. {enemy.Name}!");

            bool defending = false;

            // Updated battle loop condition to use IsAlive instead of Health > 0
            while (player.IsAlive && enemy.IsAlive)
            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine(player);
                Console.WriteLine(enemy);
                Console.WriteLine("----------------------------------");
                Console.WriteLine("Choose your action:");
                Console.WriteLine($"1) Normal Attack ({player.NormalAttackName})"); // Dynamically shows normal attack name
                Console.WriteLine("2) Defend (Reduce incoming damage)");
                Console.WriteLine($"3) Special Ability ({player.SpecialAbilityName})"); // Dynamically shows ability name

                // 2. Only displays if the hero implements IHealable
                if (player is IHealable)
                {
                    Console.WriteLine("4) Heal (Restore 20 HP)");
                    Console.WriteLine("5) Quit Battle");
                }
                else
                {
                    Console.WriteLine("4) Quit Battle");
                }

                Console.Write("Choice: ");

                string input = Console.ReadLine();
                Console.WriteLine();

                defending = false; // Reset defense state to default from previous turn

                switch (input)
                {
                    case "1":
                        player.PerformNormalAttack(enemy);
                        break;

                    case "2":
                        Console.WriteLine($"{player.Name} takes a defensive stance, bracing for impact.");
                        defending = true;
                        break;

                    case "3":
                        player.UseSpecialAbility(enemy);
                        break;

                    // 3. HEAL & QUIT HANDLING: Checks if player is IHealable when "4" is pressed
                    case "4":
                        if (player is IHealable healer)
                        {
                            healer.Heal(20);
                        }
                        else
                        {
                            Console.WriteLine("You fled from the battle!");
                            return;
                        }
                        break;

                    case "5":
                        if (player is IHealable)
                        {
                            Console.WriteLine("You fled from the battle!");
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
                    break;
                }

                // Enemy's turn to attack
                Console.WriteLine($"\n[Enemy Turn]");

                if (defending)
                {
                    // If defending, reduce incoming enemy damage further
                    Console.WriteLine($"{player.Name}'s defensive stance absorbs some of the blow!");
                    enemy.PerformNormalAttack(player);
                }
                else
                {
                    // Standard polymorphic enemy attack
                    enemy.PerformNormalAttack(player);
                }

                // Updated check if player is defeated uses IsAlive property instead of Health > 0
                if (!player.IsAlive)
                {
                    Console.WriteLine($"\nDefeat! {player.Name} has fallen in battle...");
                    break;
                }
            }
        }
    }
}
