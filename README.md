# Uzbekistan Life Simulator

A mobile-optimized open-world life and driving simulator based on Uzbekistan.

## Project direction
- Platform: Android
- Engine: Unity 6 LTS (exact editor version will be pinned when the Unity project is generated)
- Render pipeline: Universal Render Pipeline (URP)
- First playable region: Samarkand, Uzbekistan
- Modes: Offline single-player with AI traffic; online shared-world multiplayer planned
- Combat: None

## Current status
**Pre-production / code foundation.** This repository contains Unity-ready C# source and technical documentation. It is not yet a complete Unity project and cannot produce an APK until opened and configured in Unity Editor.

## Development constraints
Initial workflow: Android phone + GitHub. Unity Editor is not available on the phone, so scene creation, package resolution, model import, profiling, and Android builds require a compatible desktop or managed cloud build environment.

## First milestone: 0.1 Foundation
1. Establish Unity project structure.
2. Add platform-independent game mode and session configuration.
3. Add touch-friendly vehicle input abstraction.
4. Add a WheelCollider-based vehicle controller.
5. Add a lightweight FPP/TPP follow camera.
6. Document the Samarkand vertical-slice plan.

## Repository layout
- `Assets/Scripts/Core`: bootstrap and session configuration.
- `Assets/Scripts/Vehicles`: touch input and starter vehicle physics.
- `Assets/Scripts/Cameras`: FPP/TPP camera foundation.
- `Assets/Scripts/World`: world-region configuration.
- `Assets/Scripts/Offline`: local save data and persistence.
- `Documentation`: architecture, roadmap, and setup notes.

## Important
Online networking is not implemented yet. The authoritative server, accounts, persistence, anti-cheat, and large-scale regional simulation will be developed and load-tested separately. One logical world will require multiple coordinated server processes, not one physical machine.
