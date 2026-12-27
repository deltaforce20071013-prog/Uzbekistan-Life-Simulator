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

### 0.1 Foundation source
- Game mode and session configuration.
- Touch-friendly vehicle input abstraction.
- WheelCollider-based starter vehicle controller.
- Lightweight FPP/TPP follow camera.
- Region configuration and local save foundation.

### 0.2 Vehicle engineering preparation
- Original fictional sedan dimensions, hierarchy, pivots, materials, and export requirements documented in `Documentation/VEHICLE_MODEL_SPEC.md`.
- `VehicleDefinition.cs` provides per-vehicle tuning data.
- `VehicleMobileInputRouter.cs` and `VehicleInputButton.cs` provide independent multi-touch steering and pedal input routing.

**Validation status:** These scripts have been committed and retrieved from GitHub for verification. They have not yet been compiled or tested in Unity Editor or on an Android device.

## Development constraints
Initial workflow: Android phone + GitHub. Unity Editor is not available on the phone, so scene creation, package resolution, model import, profiling, and Android builds require a compatible desktop or managed cloud build environment.

## First playable milestones
1. 0.1 Foundation: project structure and core source.
2. 0.2 Vehicle engineering: original sedan asset, physics tuning, and mobile HUD.
3. 0.3 Samarkand vertical slice: a small, accurate first driving area.
4. 0.4 Offline life simulation: jobs, traffic, and local progression.
5. 0.5 Online foundation: accounts, persistence, and regional server coordination.

## Repository layout
- `Assets/Scripts/Core`: bootstrap and session configuration.
- `Assets/Scripts/Vehicles`: vehicle input, mobile controls, definitions, and starter physics.
- `Assets/Scripts/Cameras`: FPP/TPP camera foundation.
- `Assets/Scripts/World`: world-region configuration.
- `Assets/Scripts/Offline`: local save data and persistence.
- `Documentation`: architecture, roadmap, Android workflow, and vehicle model specification.

## Important
Online networking is not implemented yet. The authoritative server, accounts, persistence, anti-cheat, and large-scale regional simulation will be developed and load-tested separately. One logical world will require multiple coordinated server processes, not one physical machine.
