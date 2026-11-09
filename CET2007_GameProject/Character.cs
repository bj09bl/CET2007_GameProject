using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal class Character
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Health { get; set; }
        public int AttackPower { get; set; }
        public int DefencePower { get; set; }

        public Character(int id, string name, int health, int attackPower, int defencePower)
        {
            Id = id;
            Name = name;
            Health = health;
            AttackPower = attackPower;
            DefencePower = defencePower;
        }
        public virtual void TakeDamage(int amount)
        {
            int damageTaken = amount - DefencePower;
            if (damageTaken < 1) damageTaken = 1; // Minimum 1 damage
            Health -= damageTaken;
            if (Health < 0) Health = 0;
        }

        public virtual void UseSpecialAbility(Character target)
        {
            Console.WriteLine($"{Name} uses a special ability on {target.Name}!");
            target.TakeDamage(AttackPower);
        }

        public override string ToString()
        {
            return $"{Name} | HP: {Health} | Atk: {AttackPower} | Def: {DefencePower}";
        }
    }
}
