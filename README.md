# Lilly Transport Speed

RimWorld 1.7 mod. Controls world-map travel speed for Gravships and shuttle flights.

## Features

- **Gravship speed multiplier**: changes the per-tick travel progress of `RimWorld.Planet.Gravship`.
- **Default shuttle multiplier**: fallback multiplier for shuttle ThingDefs without an individual override.
- **Per-shuttle ThingDef multiplier**: automatically lists active ThingDefs containing `CompProperties_Shuttle`, including definitions added by other mods.
- Slider range: 0.1x to 100.0x. 1.0x is vanilla speed.
- Ordinary drop-pod travel is not changed because the shuttle patch checks for `CompShuttle`.
- Fuel use, fuel-per-tile, maximum launch distance, destination selection, landing, and caravan movement are not changed.

## Compatibility notes

The vanilla flight path for a shuttle uses `TravellingTransporters`. The mod reads its private `Shuttle` property and checks whether the actual transported Thing has `CompShuttle`. This supports vanilla and modded shuttle ThingDefs that use the game's `CompShuttle` component.

A modded vehicle that implements an entirely separate flight system or does not use `CompShuttle` is outside this common hook and needs a dedicated compatibility patch. The settings UI discovers shuttle definitions from `CompProperties_Shuttle` at runtime.

## Build

The project follows the relative-path layout and SDK target from `RimWorldLilly/RimWorldModBase`:

- `Source/Mod.csproj`
- `Build.bat`
- RimWorld 1.7 `Assembly-CSharp.dll` at the game root (not `RimWorldWin64_Data/Managed`)
- Harmony 3.0 from the Workshop relative path configured in the template
- .NET SDK 10 이상
- 빌드 스크립트는 실행 위치와 관계없이 `%~dp0`를 기준으로 게임 루트 및 Harmony 경로를 계산하고, MSBuild에 넘기기 전에 절대경로로 정규화합니다.

Place this folder under `RimWorld/Mods/` and run `Build.bat` from the mod root.
