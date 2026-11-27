using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Wizard character with low health but powerful damage-dealing spells.
    /// </summary>
    internal class Wizard : Character, IHealable
    {
        /// <summary>
        /// Initializes a new instance of the Wizard class with unique stats.
        /// </summary>
        public Wizard(int id, string name) : base(id, name, health: 50, attackPower: 17, defencePower: 4)
        {
        }

        public string HealAbilityName => "Potion";
        public bool HealUsed { get; set; } = false;
        public override string NormalDamageType => "force";
        public override string NormalAttackName => "Magic Missile";
        public override string SpecialDamageType => "fire";
        public override string SpecialAttackName => "Fireball";
        public override double SpecialDamageMultiplier => 1.75;

        public void Heal(int amount)
        {
            if (HealUsed)
            {
                Console.WriteLine($"{Name} has already used {HealAbilityName} this battle!");
                return;
            }

            HealUsed = true;
            int actualHeal = Math.Min(amount, MaxHealth - Health);
            Health += actualHeal;
            Console.WriteLine($"{Name} drinks a {HealAbilityName} and restores {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
        }

        public void ResetHeal()
        {
            HealUsed = false;
        }

        public override void UseNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ApplyColorToAttack($"{Name} casts a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        /// <summary>
        /// Wizard special ability: casts a fireball spell at the target.
        /// </summary>
        public override void UseSpecialAttack(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAttackName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int damage = CalculateSpecialDamage(target);
            ApplyColorToAttack($"{Name} hurls a ", SpecialAttackName, " at", target, damage, SpecialDamageType);
        }
    }
}