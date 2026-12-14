# Contributing

## Workflow
- Use feature branches and focused commits.
- Keep gameplay systems modular and testable.
- Do not commit generated Unity Library, Temp, Build, or IDE files.
- Document Android device tests with device model, Android version, graphics API, and build identifier.

## Art and audio policy
Only commit original assets, public-domain assets, or assets with documented licenses. Do not upload television footage, soundtrack recordings, actor photos, or ripped game assets. Exact likenesses and series-specific material require permission from the relevant rights holders and performers.

## Performance
The first Android target is a Galaxy A53-class device. Avoid assuming that Snapdragon-only optimizations work on Exynos/Mali hardware. Test Vulkan and fallback graphics paths separately on real devices.
