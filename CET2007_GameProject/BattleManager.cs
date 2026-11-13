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
        public void StartBattle(Character player)
        {
            // Create a simple computer-controlled enemy
            Character enemy = new Character(99, "Goblin Brute", 60, 14, 4);

            Console.WriteLine($"\n=== BATTLE START ===");
            Console.WriteLine($"You ({player.Name}) vs. {enemy.Name}!");

            bool defending = false;

            while (player.Health > 0 && enemy.Health > 0)
            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine(player);
                Console.WriteLine(enemy);
                Console.WriteLine("----------------------------------");
                Console.WriteLine("Choose your action:");
                Console.WriteLine($"1) Normal Attack ({player.NormalAttackName})"); // Dynamically shows normal attack name
                Console.WriteLine("2) Defend (Reduce incoming damage)");
                Console.WriteLine($"3) Special Ability ({player.SpecialAbilityName})"); // Dynamically shows ability name
                Console.WriteLine("4) Quit Battle");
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

                    case "4":
                        Console.WriteLine("You fled from the battle!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. You hesitated and lost your turn!");
                        break;
                }
                // Check if enemy is defeated
                if (enemy.Health <= 0)
                {
                    Console.WriteLine($"\nVictory! {enemy.Name} has been defeated!");
                    break;
                }

                // Enemy's turn to attack
                Console.WriteLine($"\n[Enemy Turn]");
                int incomingDamage = enemy.AttackPower;

                if (defending)
                {
                    // If defending, reduce incoming enemy damage further
                    incomingDamage -= 5;
                    if (incomingDamage < 1) incomingDamage = 1;
                    Console.WriteLine($"{player.Name}'s defensive stance absorbs some of the blow!");
                }

                player.TakeDamage(incomingDamage);
                Console.WriteLine($"{enemy.Name} attacks {player.Name} for {incomingDamage} damage.");

                // Check if player is defeated
                if (player.Health <= 0)
                {
                    Console.WriteLine($"\nDefeat! {player.Name} has fallen in battle...");
                    break;
                }
            }
        }
    }
}
