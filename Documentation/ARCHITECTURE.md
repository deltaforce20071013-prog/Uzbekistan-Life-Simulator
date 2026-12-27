# Technical Architecture

## Client
Unity Android client using URP. The client handles rendering, input, audio, local presentation, and controls. It must not authoritatively award currency, ownership, job rewards, or online vehicle state.

## Simulation modes
- Offline: local simulation, local AI traffic, and local save data.
- Online: server-authoritative simulation. The client sends input intent; the server validates and publishes accepted state.

Both modes share domain concepts while keeping transport and persistence behind interfaces.

## World streaming
The world is divided into geographic regions and smaller streamable chunks. Each chunk has a stable ID and geographic bounds. The client loads nearby content and unloads distant content. Region boundaries must not appear as separate worlds to players.

## Shared-world multiplayer
“One world” means one logical persistent world, not one physical server. A coordinator assigns players and simulation areas to regional workers. Nearby entities are replicated at a controlled rate; distant entities are simplified or not replicated. Cross-region handoff preserves player identity and state.

## Backend responsibilities
- Authentication and account security
- Player profile and inventory persistence
- Vehicle ownership and garage records
- Economy and job transactions
- World/region coordination
- Telemetry, moderation, and abuse prevention

## Initial technology direction
- Unity + URP for Android client
- C# dedicated simulation services, benchmarked before commitment
- PostgreSQL for durable relational records
- Redis for ephemeral presence/cache where justified
- Object storage/CDN for large world assets
- Networking transport selected after a measured prototype

Never commit API keys, passwords, signing keys, or production credentials.
