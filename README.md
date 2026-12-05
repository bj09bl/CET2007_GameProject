# CET2007_GameProject

Made by: Liam Darby

## Description
A turn-based fantasy console game made in C# in Visual Studio 2026 where you pick a hero, fight enemies, and level up.

## How to Run
1. Open the .slnx solution file in **Visual Studio 2026**.
2. Run CET2007_GameProject.

## Features & Design Choices
- **Characters & Roster:** CharacterFactory uses a factory design pattern to create characters and allow for the overriding of attacks, special attacks, and damage types to keep things modular. IHealable is a seperate interface so only some classes can access healing abilities.

- **Combat & Logging:** BattleManager runs turns, special attack cooldowns, defending damage reduction, and level-up rewards. Logger uses a Singleton design pattern so everything writes to one log file without passing a logger around everywhere.

- **Search & Sorting:** GameManager uses linear search and bubble sort on character lists, which are more than adequate in efficiency for the roster size.

- **Saving & Loading:** FileManager uses CharacterSave to save and load character data as JSON, with error handling if a file is missing or broken.
