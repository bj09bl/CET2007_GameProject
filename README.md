# CET2007_GameProject

A C# console turn-based game, demonstrating object-oriented programming, roster management, searching and sorting algorithms, JSON persistence, and event logging.

## Features
- **Character & Enemy Rosters:** Hero classes (`Paladin`, `Rogue`, `Wizard`) alongside enemy classes across tiers (`Wolf`, `Goblin`, `Spider`, `Skeleton`, `Orc`, `Golem`, `Lich`, `Giant`, `Demon`, `Dragon`).
- **OOP & Interfaces:** Base `Character` class with inheritance, polymorphism, encapsulation, and the `IHealable` interface for healing characters.
- **Turn-Based Combat (`BattleManager`):** Normal attacks, special abilities with cooldowns, healing for `IHealable` heroes, and battle logging via a Singleton `Logger`.
- **Search & Sorting (`GameManager`):** Linear search by ID or name and bubble sort algorithms (by attack power, max HP, defence power, and name), paired with roster inspection.
- **Data Persistence (`FileManager` & `CharacterSave`):** Saves and loads hero progression/rosters to JSON with error handling.

## How to Run
1. Open the solution in **Visual Studio**.
2. Build and run `CET2007_GameProject`.
3. Use the console menu to inspect/search/sort rosters, start battles, or manage saved progress.
