# Sync Dash

A hyper-casual Unity game that simulates real-time multiplayer synchronization locally.

## Concept
Sync Dash is a single-player hyper-casual game where the screen is split into two halves:

- **Right Side:** Player-controlled glowing cube
- **Left Side:** A ghost player that mirrors the player’s actions with a slight delay, simulating a real multiplayer network sync

No real multiplayer server is used. The multiplayer experience is simulated locally using buffered player state data.

---

## Gameplay Preview 🎮
▶ **Gameplay Video:**  
https://drive.google.com/file/d/13DbMoqX_f2grsxvW2ulDC2Tix9FTurZ8/view?usp=sharing

---

## Core Features
- Automatic forward movement
- Tap / Space to jump
- Obstacle avoidance
- Collectible orbs and scoring
- Increasing game speed over time
- Game over and restart flow

---

## Simulated Multiplayer Sync
- Player actions are captured and stored in a local data buffer (queue)
- The ghost player reads this data with a configurable delay
- Smooth interpolation is applied to avoid jitter
- This approach mimics real-time network synchronization without using any server or multiplayer framework

---

## Technical Details
- **Engine:** Unity 2021+
- **Language:** C#
- **State Sync:** Queue-based local buffering
- **Physics:** Rigidbody-based movement
- **Optimization:** Object pooling for obstacles and collectibles
- **Platform:** Mobile-focused (APK build)

---

## Controls
- **Tap / Left Mouse Button / Space** → Jump

---

## Project Structure
- Clean separation of gameplay, sync logic, and UI
- Unity-recommended `.gitignore` used
- No generated folders (Library, Temp, Logs) committed

---

## Author
**Deepu Prakash**  
Unity Game Developer  
Experience in 2D, 3D, and multiplayer-style game systems
