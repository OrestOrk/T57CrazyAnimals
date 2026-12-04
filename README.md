# 🐾 Crazy Animals

**Crazy Animals** is a turn-based tactical strategy game developed with Unity and C#. Control a team of animals, capture your opponent's units, defend your territory, and find a way to reach the enemy base!

## 🎮 Screenshots

\<p align="center">   \<img src="screen1.png" width="80%" alt="Main Menu"/> \</p>

\<p align="center">   \<img src="screen2.png" width="80%" alt="Gameplay"/> \</p>

\<p align="center">   \<img src="screen3.png" width="80%" alt="Battle"/> \</p>

\<p align="center">   \<img src="screen4.png" width="80%" alt="Animal Capture System"/> \</p>

\<p align="center">   \<img src="screen5.png" width="80%" alt="Game Over"/> \</p>

## ✨ Features

- **Turn-Based Gameplay** – Strategic battles where players take turns moving their units.
- **Animal Units** – Play with different animals, each having its own strength and abilities.
- **Capture System** – Capture enemy animals and place them in your territory's traps.
- **Special Combat Rules** – Unique interactions between animal types, including special Mouse vs. Elephant mechanics.
- **Base Capture** – Win by reaching the opponent's base.
- **Elimination Victory** – Win by capturing all enemy animals.
- **AI Opponent** – Play against a computer-controlled opponent with multiple difficulty levels.
- **Player vs Player** – Challenge another player locally.

## 🤖 AI System

The game features a custom AI opponent with three difficulty levels:

- **Easy** – Makes random moves.
- **Medium** – Evaluates possible moves using a scoring system.
- **Hard** – Uses additional danger evaluation to avoid risky moves.

The AI considers several factors when choosing its moves:

- Attack opportunities.
- Distance to the enemy base.
- Base defense.
- Player movement reactions.
- Potential threats from enemy units.

## 🛠️ Technologies

- **Unity** – Game engine.
- **C#** – Game logic and mechanics.
- **DOTween** – UI animations and transitions.
- **PlayerPrefs** – Local game settings and preferences.

## 🏗️ Architecture

The project follows a Controller–View approach, separating game logic from visual representation.

Main gameplay systems include:

- `GameController` – Controls the game flow, turns, and victory conditions.
- `BotAI` – Handles AI decision-making.
- `MovementSystem` – Calculates and executes unit movements.
- `CombatSystem` – Handles combat and capturing mechanics.
- `Board` – Manages the game board and tiles.
- `UnitController` – Controls individual animal units.

## 🏆 Victory Conditions

There are two ways to win:

1. **Base Capture** – Move one of your animals onto the opponent's base.
2. **Complete Elimination** – Capture all living animals belonging to your opponent.

## 🚀 Development

This project was developed as a Unity game development project, focusing on turn-based gameplay, AI decision-making, tactical mechanics, and clean code organization.

---

\<p align="center">
&#x20; Made with ❤️ using Unity and C#
\</p>
