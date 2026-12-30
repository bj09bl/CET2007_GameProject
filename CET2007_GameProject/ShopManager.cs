using System;
using System.Collections.Generic;

namespace CET2007_GameProject
{
    public class ShopManager
    {
        private readonly List<GearItem> catalog;
        private const int InnerWidth = 98;

        public ShopManager()
        {
            catalog = new List<GearItem>
            {
                // Common ("Simple ...") — Ring < Bracelet < Necklace
                new GearItem
                {
                    Id = 1,
                    Name = "Simple Ring",
                    Slot = "Ring",
                    Rarity = "Common",
                    Cost = 50,
                    BonusDefencePower = 1,
                    Description = "Plain band offering a slight shield."
                },
                new GearItem
                {
                    Id = 2,
                    Name = "Simple Bracelet",
                    Slot = "Bracelet",
                    Rarity = "Common",
                    Cost = 60,
                    BonusAttackPower = 2,
                    Description = "Light band with a modest strike boost."
                },
                new GearItem
                {
                    Id = 3,
                    Name = "Simple Necklace",
                    Slot = "Necklace",
                    Rarity = "Common",
                    Cost = 70,
                    BonusMaxHealth = 15,
                    Description = "Basic vitality charm."
                },

                // Rare ("Mighty ...") — Ring < Bracelet < Necklace
                new GearItem
                {
                    Id = 4,
                    Name = "Mighty Ring",
                    Slot = "Ring",
                    Rarity = "Rare",
                    Cost = 100,
                    HealPerTurnDiceCount = 1,
                    HealPerTurnDiceSides = 4,
                    Description = "Restores 1d4 HP at the start of each turn."
                },
                new GearItem
                {
                    Id = 5,
                    Name = "Mighty Bracelet",
                    Slot = "Bracelet",
                    Rarity = "Rare",
                    Cost = 115,
                    CooldownReduction = 1,
                    BonusAttackPower = 2,
                    Description = "Speeds up special cooldowns and adds power."
                },
                new GearItem
                {
                    Id = 6,
                    Name = "Mighty Necklace",
                    Slot = "Necklace",
                    Rarity = "Rare",
                    Cost = 130,
                    BonusMaxHealth = 25,
                    BonusDefencePower = 1,
                    Description = "Reinforced neckpiece for longer fights."
                },

                // Epic ("Majestic ...") — Ring < Bracelet < Necklace
                new GearItem
                {
                    Id = 7,
                    Name = "Majestic Ring",
                    Slot = "Ring",
                    Rarity = "Epic",
                    Cost = 180,
                    HealPerTurnDiceCount = 1,
                    HealPerTurnDiceSides = 6,
                    BonusMaxHealth = 10,
                    Description = "Regenerates 1d6 HP per turn plus bonus HP."
                },
                new GearItem
                {
                    Id = 8,
                    Name = "Majestic Bracelet",
                    Slot = "Bracelet",
                    Rarity = "Epic",
                    Cost = 200,
                    BonusAttackPower = 4,
                    CooldownReduction = 1,
                    Description = "Heavy offensive boost and faster specials."
                },
                new GearItem
                {
                    Id = 9,
                    Name = "Majestic Necklace",
                    Slot = "Necklace",
                    Rarity = "Epic",
                    Cost = 220,
                    BonusMaxHealth = 35,
                    BonusDefencePower = 2,
                    Description = "High-grade charm with strong durability."
                },

                // Legendary ("Royal ...") — Ring < Bracelet < Necklace
                new GearItem
                {
                    Id = 10,
                    Name = "Royal Ring",
                    Slot = "Ring",
                    Rarity = "Legendary",
                    Cost = 280,
                    HealPerTurnDiceCount = 2,
                    HealPerTurnDiceSides = 4,
                    BonusDefencePower = 1,
                    Description = "Steady 2d4 per-turn healing and extra shield."
                },
                new GearItem
                {
                    Id = 11,
                    Name = "Royal Bracelet",
                    Slot = "Bracelet",
                    Rarity = "Legendary",
                    Cost = 305,
                    BonusAttackPower = 6,
                    CooldownReduction = 1,
                    Description = "Potent offense with rapid ability cycling."
                },
                new GearItem
                {
                    Id = 12,
                    Name = "Royal Necklace",
                    Slot = "Necklace",
                    Rarity = "Legendary",
                    Cost = 330,
                    BonusMaxHealth = 45,
                    BonusDefencePower = 3,
                    Description = "Regal relic built for tough encounters."
                },

                // Mythical ("Godly ...") — Ring < Bracelet < Necklace
                new GearItem
                {
                    Id = 13,
                    Name = "Godly Ring",
                    Slot = "Ring",
                    Rarity = "Mythical",
                    Cost = 410,
                    HealPerTurnDiceCount = 2,
                    HealPerTurnDiceSides = 6,
                    BonusMaxHealth = 20,
                    Description = "Massive 2d6 per-turn regeneration and extra HP."
                },
                new GearItem
                {
                    Id = 14,
                    Name = "Godly Bracelet",
                    Slot = "Bracelet",
                    Rarity = "Mythical",
                    Cost = 440,
                    BonusAttackPower = 8,
                    CooldownReduction = 1,
                    BonusMaxHealth = 15,
                    Description = "Peak offensive output and cooldown speed."
                },
                new GearItem
                {
                    Id = 15,
                    Name = "Godly Necklace",
                    Slot = "Necklace",
                    Rarity = "Mythical",
                    Cost = 470,
                    BonusMaxHealth = 60,
                    BonusAttackPower = 3,
                    BonusDefencePower = 4,
                    Description = "Boss-tier relic for major endgame threats."
                }
            };
        }

        public List<GearItem> GetCatalog()
        {
            return catalog;
        }

        public void OpenShop(Character hero, Action onPurchaseAutoSave = null)
        {
            string border = new string('=', InnerWidth);
            string divider = new string('-', InnerWidth);
            string title = "ITEM SHOP";
            string centeredTitle = title.PadLeft((InnerWidth + title.Length) / 2).PadRight(InnerWidth);

            while (true)
            {
                Console.Clear();

                Character.WriteColored("+" + border + "+\n", ConsoleColor.Cyan);
                Console.Write("|");
                Character.WriteColored(centeredTitle, ConsoleColor.Yellow);
                Console.WriteLine("|");
                Character.WriteColored("+" + border + "+\n", ConsoleColor.Cyan);

                Console.Write("  Hero: ");
                Character.WriteColored($"{hero.Name} (Lv.{hero.Level})", ConsoleColor.White);
                Console.Write("  |  Gold: ");
                Character.WriteColored($"{hero.Gold}g", ConsoleColor.Yellow);
                Console.WriteLine();
                Console.WriteLine("+" + divider + "+");

                for (int i = 0; i < catalog.Count; i++)
                {
                    GearItem item = catalog[i];
                    bool owned = hero.OwnedGear.Exists(g => g.Id == item.Id);
                    ConsoleColor rarityColor = item.GetRarityColor();

                    string numCol = $"{i + 1,2})".PadRight(4);
                    string rarityTag = $"[{item.Rarity}]".PadRight(11);
                    string nameCol = item.Name.PadRight(21);
                    string slotCol = item.Slot.PadRight(8);
                    string statsText = item.GetStatSummary();
                    if (statsText.Length > 34)
                    {
                        statsText = statsText.Substring(0, 31) + "...";
                    }
                    string statsCol = statsText.PadRight(34);
                    string statusText = owned ? "[OWNED]" : $"{item.Cost}g";
                    string statusCol = statusText.PadLeft(7);

                    Console.Write("  ");
                    Console.Write(numCol);
                    Character.WriteColored(rarityTag, rarityColor);
                    Console.Write(" ");
                    Character.WriteColored(nameCol, rarityColor);
                    Console.Write(" | ");
                    Console.Write(slotCol);
                    Console.Write(" | ");
                    Console.Write(statsCol);
                    Console.Write(" | ");

                    if (owned)
                    {
                        Character.WriteColored(statusCol, ConsoleColor.Green);
                    }
                    else
                    {
                        Character.WriteColored(statusCol, hero.Gold >= item.Cost ? ConsoleColor.Yellow : ConsoleColor.DarkGray);
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("+" + divider + "+");
                Console.Write("  ");
                Character.WriteColored("0) Back to Hub\n", ConsoleColor.DarkGray);
                Console.WriteLine("+" + divider + "+");
                Console.Write("Select an item to buy: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input.");
                    Console.ReadKey();
                    continue;
                }

                if (choice == 0)
                {
                    return;
                }

                if (choice < 1 || choice > catalog.Count)
                {
                    Console.WriteLine("Item out of range.");
                    Console.ReadKey();
                    continue;
                }

                GearItem selected = catalog[choice - 1];

                if (hero.OwnedGear.Exists(g => g.Id == selected.Id))
                {
                    Console.WriteLine($"You already own {selected.Name}!");
                    Console.ReadKey();
                    continue;
                }

                if (hero.Gold < selected.Cost)
                {
                    Console.WriteLine($"Not enough gold! Need {selected.Cost}g, have {hero.Gold}g.");
                    Console.ReadKey();
                    continue;
                }

                hero.Gold -= selected.Cost;
                hero.OwnedGear.Add(selected);
                hero.EquipGear(selected);

                Console.Write("Purchased and equipped ");
                Character.WriteColored(selected.Name, selected.GetRarityColor());
                Console.WriteLine($"! Remaining Gold: {hero.Gold}g.");
                onPurchaseAutoSave?.Invoke();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }
}