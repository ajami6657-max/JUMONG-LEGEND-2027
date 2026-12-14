# Android performance target: Galaxy A53 class

This is a target profile, not a claim that the game has been tested on a physical device.

## Baseline
- ARM64 Android build.
- Exynos 1280 CPU/GPU class; Mali graphics family.
- Start with Vulkan where supported, but retain an OpenGL ES fallback.
- Target 30 FPS on the first playable build; expose a 60 FPS option only after profiling.
- Use URP, baked lighting for static environments, LOD groups, occlusion culling, and pooled combat effects.
- Avoid expensive real-time shadows on every unit. Use a small shadow distance and limited cascades.
- Compress textures for Android and keep character texture sizes conservative.
- Stream world regions rather than loading the full open world at once.

## First-device validation checklist
1. Build an ARM64 APK from the same commit being evaluated.
2. Install and launch on a Galaxy A53 / Exynos 1280 / Mali device.
3. Check rendering with Vulkan, then repeat with OpenGL ES fallback.
4. Record frame time, memory use, thermal behaviour, and battery drain during a 15-minute play session.
5. Do not mark the device as supported until the test results are recorded.

## Current status
The repository contains gameplay code foundations only. A complete Unity project, art assets, scenes, Android build pipeline, and a tested APK are still outstanding.
