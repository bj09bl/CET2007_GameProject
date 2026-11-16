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
        public Wizard(int id, string name) : base(id, name, health: 85, attackPower: 24, defencePower: 4)
        {
        }

        public void Heal(int amount)
        {
            int actualHeal = amount;
            if (Health + actualHeal > MaxHealth)
            {
                actualHeal = MaxHealth - Health;
            }

            Health += actualHeal;
            Console.WriteLine($"{Name} drinks a healing potion and restores {actualHeal} HP! (Current HP: {Health}/{MaxHealth})");
        }

        public override string NormalAttackName => "Magic Missile";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = AttackPower - target.DefencePower;
            if (normalDamage < 1) normalDamage = 1;

            target.TakeDamage(AttackPower);
            Console.WriteLine($"{Name} casts a magic missile at {target.Name} for {normalDamage} damage!");
        }

        /// <summary>
        /// Wizard special ability: casts a fireball spell at the target.
        /// </summary>
        public override void UseSpecialAbility(Character target)
        {
            int specialDamage = (AttackPower + 15) - target.DefencePower;
            if (specialDamage < 1) specialDamage = 1;

            target.TakeDamage(AttackPower + 15);
            Console.WriteLine($"{Name} hurls a fireball at {target.Name} for {specialDamage} damage!");
        }
        public override string SpecialAbilityName => "Fireball";
    }
}
