# 🐾 Crazy Animals

**Crazy Animals** is a turn-based tactical strategy game built with **Unity and C#**.

Lead your team of animals into battle, capture enemy units, defend your territory, and find the perfect strategy to conquer your opponent's base!

## 🎮 Screenshots

Explore the game interface and see Crazy Animals in action.

### Main Menu
![Main Menu](./screen1.png)

### Game Settings
![Game Settings](./screen2.png)

### Game Information
![Game Information](./screen3.png)

### AI Difficulty Selection
![AI Difficulty Selection](./screen4.png)

### Gameplay
![Gameplay](./screen5.png)

## ✨ Features

- **Turn-Based Strategy** – Take turns moving your animals and planning tactical attacks.
- **Animal Units** – Different animal types with unique strength levels.
- **Capture Mechanics** – Capture opponent's animals and place them in your territory's traps.
- **Special Combat Rules** – Unique interactions between animal types, including the Mouse vs. Elephant rule.
- **Base Invasion** – Reach the opponent's base to secure victory.
- **Elimination System** – Win by capturing all living animals of your opponent.
- **AI Opponent** – Challenge a computer-controlled player with multiple difficulty levels.
- **Local Multiplayer** – Play against another player on the same device.

## 🤖 Artificial Intelligence

Crazy Animals features a custom-built AI system designed to make strategic decisions based on the current game situation.

Three difficulty levels are available:

| Difficulty | Description |
|---|---|
| **Easy** | Selects moves randomly. |
| **Medium** | Evaluates possible moves using a scoring system. |
| **Hard** | Uses additional threat evaluation to avoid dangerous moves. |

The AI evaluates multiple factors when selecting a move:

- Attack opportunities and capture potential.
- Distance to the opponent's base.
- Defensive positioning around its own base.
- Player movement and tactical reactions.
- Potential threats from enemy units.
- Movement history to reduce repetitive decisions.

## ⚔️ Combat System

Each animal has its own strength value, which determines the outcome of most encounters.

The game also includes special combat interactions:

- A Mouse can capture an Elephant.
- An Elephant cannot capture a Mouse.
- Other encounters are determined by the animals' strength values.

## 🏆 Victory Conditions

There are two ways to win a match:

1. **Base Capture** – Move one of your animals onto the opponent's base.
2. **Complete Elimination** – Capture all living animals belonging to your opponent.

## 🏗️ Architecture

The project follows a **Controller–View architecture**, separating gameplay logic from visual representation.

Main gameplay components:

| Component | Responsibility |
|---|---|
| `GameController` | Game flow, turn management, and victory conditions. |
| `BotAI` | AI decision-making and move evaluation. |
| `MovementSystem` | Unit movement and possible move calculation. |
| `CombatSystem` | Combat and unit capturing mechanics. |
| `Board` | Board and tile management. |
| `UnitController` | Individual animal unit control. |

## 🛠️ Technologies

- **Unity** – Game engine.
- **C#** – Gameplay programming and game systems.
- **DOTween** – UI animations and transitions.
- **PlayerPrefs** – Local settings persistence.

## 🚀 About the Project

Crazy Animals is a game development project focused on combining turn-based tactical gameplay with custom AI decision-making.

The project explores game architecture, gameplay systems, combat mechanics, and strategic algorithms in Unity.

---

<p align="center">
  <b>Made with ❤️ using Unity and C#</b>
</p>
