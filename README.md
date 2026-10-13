# 🎮 Animal Matching Game

A fun and cute **2D Memory Matching Game** made with Unity.

Match the pairs of cute animals, complete multiple levels, and compete for the Top 5 high scores!

---

## ✨ Features

- Beautiful animal card matching gameplay
- Multiple difficulty levels (increasing number of cards)
- Login system with username
- Score system based on **Moves + Time Bonus**
- Total score across all levels
- Top 5 Leaderboard (local)
- Attractive UI with smooth animations
- Soft pastel / purple theme
- Background image support

---

## 🛠️ How to Play

1. Enter your **Username** and click **Start Game**
2. Click on cards to flip them
3. Find matching pairs
4. Complete the level with fewer moves and faster time to get higher score
5. Finish all levels to see your **Final Score** and the **Top 5 Leaderboard**

---

## 📁 Project Structure

Assets/
├── Images/          → Card images & backgrounds
├── Prefabs/         → Card prefab
├── Scripts/         → GameManager.cs, Card.cs
├── UI/              → UXML + USS files (Login & Win panels)
└── Scenes/          → Main game scene

---

## 🚀 How to Open the Project

1. Clone this repository
2. Open the project with **Unity 6** (or Unity 2022.3 LTS / newer)
3. Open the main scene from `Assets/Scenes`
4. Press **Play**

---

## 🎯 Levels

| Level | Pairs | Cards |
|-------|-------|-------|
| 1     | 8     | 16    |
| 2     | 12    | 24    |
| 3     | 18    | 36    |
| 4     | 24    | 48    |

---

## 💾 Data Storage

- Username and High Scores are saved locally using **PlayerPrefs**
- Top 5 scores are stored on the device

---

## 🎨 Made With

- Unity 6
- UI Toolkit (UXML + USS)
- C#

---
