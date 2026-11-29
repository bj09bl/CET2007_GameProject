using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// a Wizard hero focused on being a glass cannon with high damage and low health and defense.
    /// </summary>
    internal class Wizard : Character, IHealable
    {
        public Wizard(int id, string name) : base(id, name, health: 50, attackPower: 17, defencePower: 4)
        {
        }

        public override string Description => "A Wizard character with low health but powerful damage-dealing spells.";
        public override string DefendAbilityName => "Mage Armor";
        public string HealAbilityName => "Potion";
        public override string HealVerbPhrase => "restores";
        public bool HealUsed { get; set; } = false;
        public override string NormalDamageType => "force";
        public override string NormalAttackName => "Magic Missile";
        public override string NormalAttackPrefix => $"{Name} casts a ";
        public override string NormalAttackPreposition => " at";
        public override string SpecialDamageType => "fire";
        public override string SpecialAttackName => "Fireball";
        public override string SpecialAttackPrefix => $"{Name} hurls a ";
        public override string SpecialAttackPreposition => " at";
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
    }
}