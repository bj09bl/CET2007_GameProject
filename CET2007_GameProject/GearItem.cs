using System;
using System.Collections.Generic;

namespace CET2007_GameProject
{
    public class GearItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slot { get; set; } = string.Empty; // "Necklace", "Bracelet", or "Ring"
        public string Rarity { get; set; } = "Common"; // "Common", "Rare", "Epic", "Legendary", "Mythical"
        public int Cost { get; set; }
        public string Description { get; set; } = string.Empty;

        public int BonusMaxHealth { get; set; } = 0;
        public int BonusAttackPower { get; set; } = 0;
        public int BonusDefencePower { get; set; } = 0;
        public int CooldownReduction { get; set; } = 0;
        public int HealPerTurnDiceCount { get; set; } = 0;
        public int HealPerTurnDiceSides { get; set; } = 0;
        public int HealPerTurnBonus { get; set; } = 0;

        public ConsoleColor GetRarityColor()
        {
            switch (Rarity?.ToLower())
            {
                case "common":
                    return ConsoleColor.DarkGray;
                case "rare":
                    return ConsoleColor.Blue;
                case "epic":
                    return ConsoleColor.Magenta;
                case "legendary":
                    return ConsoleColor.Yellow;
                case "mythical":
                    return ConsoleColor.DarkRed;
                default:
                    return ConsoleColor.White;
            }
        }

        public string GetStatSummary()
        {
            List<string> parts = new List<string>();

            if (BonusMaxHealth != 0) parts.Add($"{(BonusMaxHealth > 0 ? "+" : "")}{BonusMaxHealth} Max HP");
            if (BonusAttackPower != 0) parts.Add($"{(BonusAttackPower > 0 ? "+" : "")}{BonusAttackPower} Atk");
            if (BonusDefencePower != 0) parts.Add($"{(BonusDefencePower > 0 ? "+" : "")}{BonusDefencePower} Def");
            if (CooldownReduction != 0) parts.Add($"-{CooldownReduction} Special CD");
            if (HealPerTurnDiceCount > 0 && HealPerTurnDiceSides > 0)
            {
                string bonusText = HealPerTurnBonus > 0 ? $" +{HealPerTurnBonus}" : "";
                parts.Add($"{HealPerTurnDiceCount}d{HealPerTurnDiceSides}{bonusText} heal/turn");
            }

            return parts.Count > 0 ? string.Join(", ", parts) : Description;
        }
    }
}