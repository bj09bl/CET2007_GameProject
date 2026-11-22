using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Serializable character's stats and level/XP progression for JSON persistence.
    /// </summary>
    internal class CharacterSave
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Level { get; set; }
        public int Experience { get; set; }
        public int ExperienceToNextLevel { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int AttackPower { get; set; }
        public int DefencePower { get; set; }

        /// <summary>
        /// Formats the saved character for display.
        /// </summary>
        public override string ToString()
        {
            string title = $"Lv.{Level} {Name}";
            return $"ID: {Id} | {title,-20} | XP: {Experience}/{ExperienceToNextLevel} | HP: {Health}/{MaxHealth} | ATK: {AttackPower} | DEF: {DefencePower}";
        }
    }
}