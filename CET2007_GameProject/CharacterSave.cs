using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Serializable character's stats, progression, gold, and gear for JSON persistence.
    /// </summary>
    public class CharacterSave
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
        public int Gold { get; set; }
        public List<int> OwnedGearIds { get; set; } = new List<int>();
        public int? EquippedNecklaceId { get; set; }
        public int? EquippedBraceletId { get; set; }
        public int? EquippedRingId { get; set; }

        /// <summary>
        /// Formats the saved character for display.
        /// </summary>
        public override string ToString()
        {
            int gearCount = OwnedGearIds != null ? OwnedGearIds.Count : 0;
            string title = $"Lv.{Level} {Name}";
            return $"ID: {Id} | {title,-20} | XP: {Experience}/{ExperienceToNextLevel} | HP: {Health}/{MaxHealth} | ATK: {AttackPower} | DEF: {DefencePower} | Gold: {Gold}g | Gear: {gearCount}";
        }
    }
}