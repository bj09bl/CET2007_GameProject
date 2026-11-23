using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal interface IHealable
    {
        int MaxHealth { get; }
        string HealAbilityName { get; }
        bool HealUsed { get; }
        void ResetHeal();
        void Heal(int amount);
    }
}
