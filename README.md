<h1 align="center">⚔️ RPG Game</h1>

<p align="center">
  A turn-based role-playing game written in <b>C# / .NET</b>, built to practice clean object-oriented design,
  game-loop architecture and maintainable code.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#"/>
  <img src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET"/>
  <img src="https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white" alt="Visual Studio"/>
  <img src="https://img.shields.io/badge/status-active-success?style=for-the-badge" alt="Status"/>
</p>

---

## 📖 Table of Contents

- [About](#-about)
- [Features](#-features)
- [Tech Stack](#-tech-stack)
- [Architecture](#-architecture)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [How to Play](#-how-to-play)
- [C# Concepts Demonstrated](#-c-concepts-demonstrated)
- [Challenges & What I Learned](#-challenges--what-i-learned)
- [Roadmap](#-roadmap)
- [Author](#-author)

---

## 🎯 About

**RPG Game** is a console role-playing game where the player creates a hero,
explores the world, fights enemies in turn-based combat, collects items and levels up.

I built this project to strengthen my C# skills beyond tutorials. It's a complete, working
application with clear separation of concerns, extensible game entities and readable, well-organized code.

---

## ✨ Features

- 🧙 **Character creation**: choose a name and class (e.g. Warrior / Mage / Archer)
- ⚔️ **Turn-based combat** with attack, defend and special abilities
- 📈 **Leveling system**: gain XP, level up and improve stats
- 🎒 **Inventory**: collect, equip and use items and potions
- 👹 **Varied enemies** with different stats and behaviors
- 🎲 **Randomness**: critical hits, dodge chance and random encounters
- 💾 **Save / Load** game progress
- 🛡️ **Input validation** so invalid user input never crashes the game

---

## 🛠 Tech Stack

| Category        | Technology                                   |
|-----------------|----------------------------------------------|
| Language        | C#                                           |
| Framework       | .NET                                         |
| UI              | Console                                      |
| IDE             | Visual Studio / VS Code / JetBrains Rider    |
| Version Control | Git & GitHub                                 |

---

## 🏗 Architecture

The game is organized around a central **game loop** and a hierarchy of game entities.
Shared behavior lives in abstract base classes, and specific behavior is implemented in derived classes.

```mermaid
classDiagram
    class Character {
        <<abstract>>
        +string Name
        +int Health
        +int Attack
        +int Defense
        +int Level
        +TakeDamage(int amount)
        +bool IsAlive()
        +Attack(Character target)*
    }
    class Player {
        +Inventory Inventory
        +int Experience
        +GainExperience(int xp)
        +LevelUp()
    }
    class Enemy {
        +int ExperienceReward
        +ChooseAction()
    }
    class Item {
        <<abstract>>
        +string Name
        +Use(Player player)*
    }
    class Weapon
    class Potion
    class Inventory {
        +List~Item~ Items
        +Add(Item item)
        +Remove(Item item)
    }
    class GameManager {
        +Start()
        +GameLoop()
        +Battle(Player p, Enemy e)
    }

    Character <|-- Player
    Character <|-- Enemy
    Item <|-- Weapon
    Item <|-- Potion
    Player "1" *-- "1" Inventory
    Inventory "1" o-- "*" Item
    GameManager --> Player
    GameManager --> Enemy
```

**Design principles applied:**
- **Single Responsibility**: each class has one clear job (combat logic, inventory, UI and so on)
- **Open/Closed**: new enemies, classes or items can be added by extending base classes, without changing existing code
- **Encapsulation**: game state is protected behind properties and methods, not exposed fields

---

## 📁 Project Structure

```
RPG-game/
├── Program.cs              # Entry point
├── Game/
│   └── GameManager.cs      # Main game loop and flow
├── Characters/
│   ├── Character.cs        # Abstract base class
│   ├── Player.cs
│   └── Enemy.cs
├── Items/
│   ├── Item.cs
│   ├── Weapon.cs
│   └── Potion.cs
├── Systems/
│   ├── CombatSystem.cs
│   └── Inventory.cs
└── README.md
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download)

### Run from the command line
```bash
git clone https://github.com/danielbarsh/RPG-game.git
cd RPG-game
dotnet build
dotnet run
```

### Run in Visual Studio
1. Open the `.sln` file
2. Press **F5** to build and run

---

## 🎮 How to Play

| Key / Option | Action          |
|--------------|-----------------|
| `1`          | Attack          |
| `2`          | Defend          |
| `3`          | Use item        |
| `4`          | Flee            |
| `I`          | Open inventory  |
| `Q`          | Quit            |

Defeat enemies to earn XP, level up and become strong enough to face the final boss.

---

## 🧠 C# Concepts Demonstrated

- **OOP fundamentals**: classes, objects, encapsulation, inheritance and polymorphism
- **Abstract classes & interfaces**: `abstract` members and `virtual` / `override`
- **Collections & Generics**: `List<T>`, `Dictionary<TKey, TValue>`
- **LINQ**: querying and filtering the inventory and enemy lists
- **Enums**: character classes, item types and game states
- **Exception handling**: `try` / `catch` for safe user input and file I/O
- **Properties**: auto-properties and validation in setters
- **Randomness**: `System.Random` for combat mechanics
- **File I/O / Serialization**: saving game state to JSON (`System.Text.Json`)
- **Clean code**: meaningful naming, small methods and no magic numbers

---

## 💡 Challenges & What I Learned

- **Designing an extensible class hierarchy**: my first version used many `if/else` checks per enemy type.
  I refactored it to polymorphism, so adding a new enemy now means only adding one new class.
- **Keeping the game loop readable**: I separated input handling, game logic and output
  so each part can be changed independently.
- **Balancing game mechanics**: tuning damage formulas and XP curves taught me to keep config values
  in one place instead of scattering them through the code.

---

## 🗺 Roadmap

- [ ] Unit tests with **xUnit / NUnit**
- [ ] More character classes and skill trees
- [ ] Shops and an in-game economy
- [ ] Graphical UI version
- [ ] Persistent high-score table

---

## 👤 Author

**Daniel Bar**

- GitHub: [@danielbarsh](https://github.com/danielbarsh)

> 💼 Open to Junior C# / .NET Developer opportunities.

---

<p align="center">⭐ If you liked this project, feel free to give it a star!</p>
