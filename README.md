# CET2007_GameProject

Made by: Liam Darby

A C# turn-based console game where you pick a hero, fight enemies, and level up.

## How to Run
1. Open the .slnx solution file in **Visual Studio**.
2. Build and run CET2007_GameProject.

## Features & Design Choices
- **Characters & Roster:** Heroes (Paladin, Rogue, Wizard) and enemies inherit from the Character base class so stats and basic actions stay consistent while each one can override its own attacks, special moves, and damage types. IHealable is kept as a separate interface so only healing classes like Paladin and Wizard get healing actions.
- **Combat & Logging:** BattleManager runs turns, special move cooldowns, defending damage reduction, and level-up rewards. Logger uses a Singleton design pattern so everything writes to one log file without passing a logger around everywhere.
- **Search & Sorting:** GameManager uses linear search (by ID or name) and bubble sort on character lists, which is easy to follow and more than fast enough for the roster size.
- **Saving & Loading:** FileManager uses CharacterSave to save and load character data as JSON, with error handling if a file is missing or broken.
