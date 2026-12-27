# Development Roadmap

## 0.1 — Foundation
- [x] Repository and technical baseline
- [x] Core game mode and session abstractions
- [x] Touch-friendly vehicle input API
- [x] Basic WheelCollider vehicle controller
- [x] FPP/TPP camera foundation
- [ ] Open in Unity Editor and resolve packages
- [ ] Create test scene and validate on Android

## 0.2 — Driving Prototype
- Greybox test road and terrain
- Original sedan model and separate wheel meshes
- Tune suspension, steering, braking, and traction
- Mobile HUD and multi-touch controls
- Vehicle audio and lights

## 0.3 — Samarkand Vertical Slice
- Import properly licensed geographic road data
- Build a small representative Samarkand district
- Add road markings, intersections, buildings, and landmarks
- Add AI traffic lanes and traffic lights
- Profile memory, CPU, GPU, and thermal behavior

## 0.4 — Offline Life Simulation
- Player profile and local save migration
- Basic jobs, money, fuel, and vehicle ownership
- AI traffic and offline world simulation

## 0.5 — Online Foundation
- Account and authentication service
- Server-authoritative vehicle state and economy
- Presence, nearby-player replication, reconnect handling
- Persistent player and vehicle data
- Security, moderation, and load testing

## Long-term — Uzbekistan
- Expand Samarkand district by district
- Add other cities and regions
- Seamless travel between streamed regions
- Scale regional simulation through coordinated server fleets
