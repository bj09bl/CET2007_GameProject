using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal class Dragon : Character
    {
        public Dragon(int id, string name = "Elder Dragon") : base(id, name, health: 120, attackPower: 22, defencePower: 10)
        {
        }

        public override string NormalAttackName => "Tail Whip";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = CalculateNormalDamage(target);
            Console.WriteLine($"{Name} lashes out with a heavy tail at {target.Name} for {normalDamage} damage!");
            target.TakeDamage(normalDamage);
        }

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
            Console.WriteLine($"{Name} incinerates {target.Name} with Dragon Breath for {specialDamage} massive damage!");
            target.TakeDamage(specialDamage);
        }
    }
}