# World Travel Implementation

This milestone provides a data-driven destination catalog, route gates, and a runtime destination-selection panel.

## Files
- `Assets/Data/world_locations.json`: region and destination catalog. Each location is a JSON object with `id`, `name`, and `type`, matching Unity serialization.
- `Assets/Data/world_routes.json`: directed travel links between story locations.
- `Assets/Scripts/World/WorldMapDatabase.cs`: loads and searches the location catalog.
- `Assets/Scripts/World/WorldTravelController.cs`: checks route gates and changes the current destination.
- `Assets/Scripts/World/WorldMapUI.cs`: builds a scrollable runtime map panel with region headings and destination buttons.

## Unity setup
1. Add an empty GameObject named `WorldSystems` to the gameplay scene.
2. Attach `WorldTravelController` and assign `Assets/Data/world_routes.json` to its `routesJson` field.
3. Set the starting location ID to `buyeo_palace`.
4. Add another GameObject named `WorldMapUI` and attach the `WorldMapUI` component.
5. Assign `Assets/Data/world_locations.json` to `locationsJson`; drag the `WorldSystems` object into `travelController`.
6. The panel is generated at runtime. Only destinations reachable from the current location with completed unlock flags are clickable.
7. Connect `onTravelStarted` and `onTravelCompleted` to scene-loading or transition handlers as those systems are implemented.
8. Call `CompleteUnlockFlag` from the quest completion system when a chapter gate is cleared.

## Current behavior and limitations
- The map panel is a runtime UI list grouped by region, not yet a geographic illustrated map.
- Selecting an available destination calls `TryTravel` and immediately updates the current location. It does not yet load 3D scenes, animate a horse ride, or persist progress between sessions.
- Routes are directed; add a reverse route explicitly when return travel should be possible.
- Travel minutes are design estimates, not real-time waits.
- Load only the active region and nearby content. Profile memory, draw calls, and frame time on the Exynos 1280 / Mali target before increasing world density.
- This Unity source has not yet been compiled in Unity or tested on a device. No installable APK is produced by this milestone.
