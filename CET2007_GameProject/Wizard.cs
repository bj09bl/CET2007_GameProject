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

        public void Heal(int amount)
        {
            int actualHeal = amount;
            if (Health + actualHeal > MaxHealth)
            {
                actualHeal = MaxHealth - Health;
            }

            Health += actualHeal;
            Console.WriteLine($"{Name} drinks a {HealAbilityName} and restores {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
        }

        public override string NormalAttackName => "Magic Missile";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            Console.WriteLine($"{Name} casts a {NormalAttackName} at {target.Name} for {normalDamage} damage!");
            target.TakeDamage(normalDamage);
        }

        public override string SpecialAbilityName => "Fireball";

        public override int CalculateSpecialDamage(Character target)
        {
            int damage = (AttackPower + 15) - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        /// <summary>
        /// Wizard special ability: casts a fireball spell at the target.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            if (SpecialAbilityUsed)
            {
                Console.WriteLine($"{Name} has already used {SpecialAbilityName} this battle!");
                return;
            }

            SpecialAbilityUsed = true;
            int specialDamage = CalculateSpecialDamage(target);
            Console.WriteLine($"{Name} hurls a {SpecialAbilityName} at {target.Name} for {specialDamage} damage!");
            target.TakeDamage(specialDamage);
        }
    }
}
