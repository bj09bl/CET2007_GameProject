using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Defines healing capability and per-battle heal tracking for characters that can heal.
    /// </summary>
    internal interface IHealable
    {
        /// <summary>
        /// Gets the maximum health cap used to prevent healing beyond the character's maximum health.
        /// </summary>
        int MaxHealth { get; }

        /// <summary>
        /// Gets the display name of the character's healing ability.
        /// </summary>
        string HealAbilityName { get; }

        /// <summary>
        /// Gets whether the character has already used their heal during the current battle.
        /// </summary>
        bool HealUsed { get; }

        /// <summary>
        /// Resets heal availability for a new battle.
        /// </summary>
        void ResetHeal();

        /// <summary>
        /// Restores health up to the character's maximum health and marks the heal as used.
        /// </summary>
        void Heal(int amount);
    }
}
