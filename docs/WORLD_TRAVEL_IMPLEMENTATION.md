# World Travel Implementation

This milestone adds a lightweight data-driven travel foundation.

## Files
- `Assets/Data/world_locations.json`: region and destination catalog.
- `Assets/Data/world_routes.json`: directed travel links between discovered story locations.
- `Assets/Scripts/World/WorldMapDatabase.cs`: loads and searches the location catalog.
- `Assets/Scripts/World/WorldTravelController.cs`: checks route gates and changes the current destination.

## Unity setup
1. Add an empty GameObject named `WorldSystems` to the gameplay scene.
2. Attach `WorldTravelController`.
3. Move or copy `world_routes.json` into a Unity `Resources` folder only if loading it by Resources is later implemented; for this version, assign it directly to the serialized `routesJson` field in the Inspector.
4. Assign the start location ID `buyeo_palace`.
5. Connect `onTravelStarted` and `onTravelCompleted` to scene-loading or UI handlers.
6. Call `CompleteUnlockFlag` from the quest completion system when a chapter gate is cleared.

## Important
- Routes are directed; add a reverse route explicitly when return travel should be possible.
- Travel is currently an immediate location-state transition. It does not yet load 3D scenes, animate a horse ride, or provide a map UI.
- The listed travel minutes are design estimates, not real-time waits.
- Load only the active region and nearby content. Profile memory, draw calls, and frame time on the Exynos 1280 / Mali target before increasing world density.
