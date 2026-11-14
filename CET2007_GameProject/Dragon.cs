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
            int normalDamage = AttackPower - target.DefencePower;
            if (normalDamage < 1) normalDamage = 1;

            target.TakeDamage(AttackPower);
            Console.WriteLine($"{Name} lashes out with a heavy tail at {target.Name} for {normalDamage} damage!");
        }

        public override string SpecialAbilityName => "Dragon Breath";

        public override void UseSpecialAbility(Character target)
        {
            int specialDamage = (AttackPower + 12) - target.DefencePower;
            if (specialDamage < 1) specialDamage = 1;

            target.TakeDamage(AttackPower + 12);
            Console.WriteLine($"{Name} incinerates {target.Name} with Dragon Breath for {specialDamage} massive damage!");
        }
    }
}