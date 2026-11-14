using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal class Skeleton : Character
    {
        public Skeleton(int id, string name = "Skeleton Warrior") : base(id, name, health: 75, attackPower: 16, defencePower: 6)
        {
        }

        public override string NormalAttackName => "Bone Slash";

        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = AttackPower - target.DefencePower;
            if (normalDamage < 1) normalDamage = 1;

            target.TakeDamage(AttackPower);
            Console.WriteLine($"{Name} slashes with a rusted blade at {target.Name} for {normalDamage} damage!");
        }

        public override string SpecialAbilityName => "Shadow Strike";

        public override void UseSpecialAbility(Character target)
        {
            int specialDamage = (AttackPower + 6) - target.DefencePower;
            if (specialDamage < 1) specialDamage = 1;

            target.TakeDamage(AttackPower + 6);
            Console.WriteLine($"{Name} unleashes a Shadow Strike on {target.Name} for {specialDamage} damage!");
        }
    }
}
