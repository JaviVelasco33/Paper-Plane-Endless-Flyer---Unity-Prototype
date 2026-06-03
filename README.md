# ✈️ Paper Plane Endless Flyer - Unity Prototype

Welcome to the **Paper Plane Endless Flyer** repository! This project is a playable prototype developed in Unity, focusing on the *Hypercasual / Idle Arcade* genre. The core gameplay loop revolves around launching a paper plane, controlling its steering, and managing stat upgrades to reach greater distances across an endless desert.

The main objective of this development was to achieve a polished *game feel*, optimal mobile performance, and a physics system completely proofed against high-speed edge cases.

https://github.com/user-attachments/assets/6ec4d37f-5af6-429f-9575-44648802b866

---

## 🚀 Key Features

### 🛸 1. Uncapped Ballistic Flight System
* **Organic Trajectory:** The aircraft utilizes a hybrid artificial movement system combined with Unity's native physics. Upon launch, it describes a majestic parabolic trajectory in the sky, completely free of artificial altitude ceilings.
* **Procedural Aesthetics:** The plane's mesh visually reacts by banking and pitching dynamically based on its real-time vertical velocity vector (`Rigidbody.velocity.y`).

### ⚙️ 2. Economy & Upgrade System (Idle Progression)
The core gameplay loop is supported by three key attributes that players can upgrade using coins collected during each flight:
* **Power & Durability:** Not only scales the initial launch impulse force but also dictates the **inertia duration**. It utilizes a scaling curve (`level * 0.5s`), meaning that at level 60, the plane retains its maximum missile-like speed for 30 seconds before experiencing standard atmospheric drag.
* **Glide:** Progressively dampens baseline gravity and wind drag, allowing the aircraft to preserve horizontal momentum over significantly longer distances.
* **Offline Earnings:** A native persistence system utilizing `PlayerPrefs` that calculates the real-time elapsed duration since the last session (`DateTime`). Upon return, it awards passive income proportional to the stat's level.

### 📐 3. Conical Terrain Generator (Frustum Optimization)
To guarantee excellent performance on mobile devices, an intelligent procedural endless generator was implemented:
* **Vectorial Detection:** Utilizing dot products (`Vector3.Dot`), the script tracks the aircraft's precise forward-facing direction in real-time.
* **Dynamic Culling:** Spawns terrain chunks within a forward-facing field of view (FOV) cone and a lateral safety radius. If the player performs a sharp 180-degree turn, the system instantly destroys chunks behind the aircraft and instantiates the new frontal area, seamlessly hidden behind the horizon fog.

### 🌵 4. Gameplay Mechanics & Robustness (Anti-Clip / Physics Proofing)
* **Geysers with Fatigue:** Upward wind currents boost the plane into the sky but apply a cumulative gravity penalty (**x1.2 per impact**) to prevent infinite flight exploits and enforce strategic gameplay.
* **Continuous Collision Detection (CCD):** Configured to prevent "tunneling" (clipping through geometry), ensuring the plane registers impacts flawlessly against dunes, rocks, or trees, even at supersonic speeds.
* **Rigid Braking:** Upon collision, the `Rigidbody` instantly triggers absolute constraints (`FreezeAll`), and geyser triggers are locked out to prevent post-mortem bounces or glitchy physics behavior.

### 🏆 5. Leveling System & Player Retention
* **Distance Milestones:** Features a character level progression bar tied directly to the player's lifetime all-time high score (`HighScore`).
* **Level-Up Super Bonus:** If a player levels up during a flight, the reward collection UI automatically updates to grant a massive, high-dopamine milestone payout equivalent to `2 * HighScore`.

---

## 🛠️ Technical Breakdown

* **Engine:** Unity 2022.3.62f2
* **Language:** C#
* **Architecture:** Basic Finite State Machine (FSM) managing (`GameState.Idle`, `GameState.Flying`, `GameState.Landed`) for clean UI state transitions and gameplay flow control.
* **Persistence:** Local data storage via `PlayerPrefs`.

---

## 📁 Repository Structure

To keep the project lightweight and optimized, temporary cache directories (`Library/`, `Temp/`, etc.) have been excluded. This repository contains strictly the core development files:
* `/Assets`: All core control scripts (`PlaneController`, `WorldGenerator`, `UIManager`, `CameraController`), materials, scenes, and prefabs.
* `/ProjectSettings`: Global engine configurations (layers, tags, physics matrices).
* `/Packages`: Package manager dependency manifests.

---

## 🕹️ Setup & Installation Instructions

1. Clone this repository or download the source ZIP file.
2. Open **Unity Hub** and click *Add -> Add project from disk*.
3. Select the root folder of this project.
4. Open the main scene located at `Assets/_Project/Scenes/SampleScene.unity` and press **Play**.
