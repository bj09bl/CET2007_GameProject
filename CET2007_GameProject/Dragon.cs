using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Level 5 boss enemy with high health, high defense, and heavy breath damage.
    /// </summary>
    internal class Dragon : Character
    {
        public Dragon(int id, string name = "Ancient Dragon") : base(id, name, health: 135, attackPower: 20, defencePower: 9)
        {
            Level = 5;
        }

        public override bool ShowExperience => false;

        public override string NormalDamageType => "blunt";
        public override string NormalAttackName => "Tail Whip";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            ConsoleColor normalColor = GetDamageColor(NormalDamageType);

            Console.Write($"{Name} lashes out with a ");
            WriteColored(NormalAttackName, normalColor);
            Console.Write($" at {target.Name} for ");
            WriteColored($"{normalDamage} {NormalDamageType} damage", normalColor);
            Console.WriteLine("!");
            target.TakeDamage(normalDamage);
        }

        public override string SpecialDamageType => "fire";
        public override string SpecialAbilityName => "Dragon Breath";

        public override int CalculateSpecialDamage(Character target)
        {
            int damage = (AttackPower + 12) - target.DefencePower;
            return damage < 1 ? 1 : damage;
        }

        public override void UseSpecialAbility(Character target)
        {
            if (SpecialAbilityUsed)
            {
                Console.WriteLine($"{Name} has already used {SpecialAbilityName} this battle!");
                return;
            }

            SpecialAbilityUsed = true;
            int specialDamage = CalculateSpecialDamage(target);
            ConsoleColor specialColor = GetDamageColor(SpecialDamageType);

            Console.Write($"{Name} incinerates {target.Name} with ");
            WriteColored(SpecialAbilityName, specialColor);
            Console.Write(" for ");
            WriteColored($"{specialDamage} {SpecialDamageType} damage", specialColor);
            Console.WriteLine("!");
            target.TakeDamage(specialDamage);
        }
    }
}