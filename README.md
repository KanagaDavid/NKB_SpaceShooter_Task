# 🚀 2D Space Shooter Game

A classic 2D space shooter game developed in Unity as a technical assessment. The project focuses on demonstrating core Unity development skills, object-oriented design, performance optimization, and fundamental game mechanics.

---

## ✨ Key Features Demonstrated

* **Object Pooling:** Implemented a robust, generic **Object Pool** to manage the instantiation and recycling of high-frequency objects (Asteroids, Bullets, Explosions) for improved runtime performance and reduced garbage collection.
* **Basic Movement & Rotation:** Player movement using `Input.GetAxis` and ship rotation to aim towards the mouse cursor.
* **2D Physics & Collisions:** Utilizes Unity's 2D Rigidbody and Collider components for collision detection, handling hits between the player, bullets, and asteroids.
* **Game Management:** Implements a `GameManager` for time-based, procedural asteroid spawning logic from the edges of the screen.
* **Audio & Visual Effects:** Integration of temporary particle systems and audio sources for visual feedback on impact (e.g., the asteroid explosion).

---

## 🛠️ Project Structure and Scripts

The project is organized using five main C# scripts, each with a clear, single responsibility:

| Script Name | Responsibility | Key Mechanics |
| :--- | :--- | :--- |
| `PlayerController.cs` | Handles player input, movement, and shooting. | Calculates ship rotation based on mouse position; clamps player to screen bounds; handles bullet spawning. |
| `Asteroid.cs` | Defines asteroid movement and destruction logic. | Moves using `Transform.Translate` in a fixed direction; despawns when hit by a bullet or when moving out of bounds. |
| `Bullet.cs` | Manages bullet trajectory and lifecycle. | Moves forward; uses a `timer` to auto-despawn after a `lifetime`; handles the collision/explosion sequence on hitting an asteroid. |
| `GameManager.cs` | Controls the flow and difficulty of the game. | Uses `InvokeRepeating` to continuously call the `SpawnAsteroid` method; determines random spawn positions and initial movement direction (towards the center). |
| `ObjectPool.cs` | The central component for performance optimization. | Implements the **Singleton pattern**; initializes and manages a `Dictionary` of pooled GameObjects using a `Queue` for fast retrieval and recycling (`SpawnFromPool`). |

---

## 🚀 Getting Started

### Prerequisites

* **Unity 6.0+** (or the latest LTS version).
* C# IDE (e.g., Visual Studio, VS Code).

### Installation and Setup

1.  **Clone the Repository:**
    ```bash
    git clone https://github.com/KanagaDavid/NKB_SpaceShooter_Task.git
    cd NKB_SpaceShooter_Task
    ```
2.  **Open in Unity:** Open the cloned folder as a project in the Unity Hub.
3.  **Scene Navigation:** Navigate to the main game scene.
4.  **Run:** Press the **Play** button in the Unity Editor to start the game.

---

## 🕹️ Controls

| Action | Control |
| :--- | :--- |
| **Movement** | W, A, S, D or Arrow Keys |
| **Rotation** | Mouse Cursor Position |
| **Shoot** | Spacebar |

---

## 📝 License

This project is open-source and available under the **MIT License**.
