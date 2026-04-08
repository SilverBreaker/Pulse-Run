# Pulse Run (Unity Mobile Game)

## Overview
Pulse Run is a fast-paced survival mobile game where the player must continuously collect items while avoiding increasingly aggressive enemies.

The game combines **snake-like movement**, **resource collection**, and **enemy pressure** to create a dynamic survival experience.

---

## Core Gameplay Loop
- Player collects yellow fruits to increase score and health
- First 3 collections act as a **learning phase** (no enemies spawn)
- After that, enemies begin spawning and continuously chase the player
- Difficulty scales as score increases:
  - More enemies spawn
  - Pressure on player increases
- Player must survive by:
  - Smart movement (swipe controls)
  - Timing power-ups
  - Using fruit collection for defensive knockback

---

## Key Mechanics

### 🍎 Fruit Collection
- Increases score and health
- Triggers **knockback effect** on nearby enemies
- Core survival mechanic

### 🛡️ Shield
- Absorbs 1 hit
- Cooldown: 20 seconds

### ⚡ Stun Ability
- Knocks back and stuns enemies for 5 seconds
- Cooldown: 30 seconds

### 💠 Multiplier Orbs
- Temporarily increase score gain

---

## Enemies
- Continuously chase the player
- Become more frequent as the game progresses
- Interact with player via:
  - Knockback (on fruit collection)
  - Stun (via ability)

---

## Controls
- Swipe-based movement (mobile optimized)

---

## Difficulty Design
- Gradual onboarding (safe start with no enemies)
- Progressive difficulty scaling
- Increasing spawn rates to maintain challenge

---

## Tech Stack
- Unity (C#)
- Coroutines for timed mechanics (spawning, cooldowns)
- Object instantiation for enemies and items

---

## Status
- Completed and ready for Play Store publishing

---

## What I Learned
- Designing gameplay loops and difficulty scaling
- Implementing real-time mechanics using coroutines
- Handling player-enemy interactions and collision logic
- Building and preparing a mobile game for deployment
