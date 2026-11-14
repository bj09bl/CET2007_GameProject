using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal class Goblin : Character
    {
        public Goblin(int id, string name = "Goblin Brute") : base(id, name, health: 60, attackPower: 14, defencePower: 4)
        {
        }
        public override string NormalAttackName => "Club Smash";
        public override void PerformNormalAttack(Character target)
        {
            int normalDamage = AttackPower - target.DefencePower;
            if (normalDamage < 1) normalDamage = 1;
            target.TakeDamage(AttackPower);
            Console.WriteLine($"{Name} smashes with a club at {target.Name} for {normalDamage} damage!");
        }
        public override void UseSpecialAbility(Character target)
        {
            int specialDamage = (AttackPower + 8) - target.DefencePower; // Adjust bonus damage as needed
            if (specialDamage < 1) specialDamage = 1;
            target.TakeDamage(AttackPower + 8);
            Console.WriteLine($"{Name} performs a Frenzied Attack on {target.Name} for {specialDamage} damage!");
        }
        public override string SpecialAbilityName => "Frenzied Attack";
    }
}

 
