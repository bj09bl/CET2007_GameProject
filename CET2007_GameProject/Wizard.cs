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
        public override string SpecialAbilityName => "Fireball";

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

        public override void PerformNormalAttack(Character target)
        {
            int damage = CalculateNormalDamage(target);
            ExecuteColoredAttack($"{Name} casts a ", NormalAttackName, " at", target, damage, NormalDamageType);
        }

        public override int CalculateSpecialDamage(Character target)
        {
            int specialDamage = (int)Math.Round(AttackPower * 1.75);
            int damage = specialDamage - target.DefencePower;

            if (damage < 1)
            {
                return 1;
            }
            else
            {
                return damage;
            }
        }

        /// <summary>
        /// Wizard special ability: casts a fireball spell at the target.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            if (IsSpecialOnCooldown)
            {
                Console.WriteLine($"{Name}'s {SpecialAbilityName} is on cooldown ({SpecialCooldownRemaining} turn(s) remaining)!");
                return;
            }

            SpecialCooldownRemaining = 3;
            int damage = CalculateSpecialDamage(target);
            ExecuteColoredAttack($"{Name} hurls a ", SpecialAbilityName, " at", target, damage, SpecialDamageType);
        }
    }
}
