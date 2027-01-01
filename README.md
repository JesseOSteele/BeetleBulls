# BeetleBulls

A small Lethal Company add-on for the **Beetle Bull by Y4NGZ313**, from their
[Anomalies](https://thunderstore.io/c/lethal-company/p/Y4NGZ313/Anomalies/) mod. This repo contains none of that mod's files.

**Status:** builds, but not yet tested in game.

## What it adds

- Calm bulls now and then visit bridges and the ship
- Bridges ignore bulls
- At take-off, a bull aboard hops off (default) or rides along to the next moon

## You need

- BepInExPack and DawnLib
- `Y4NGZBeetleBull.dll` and `beetlebull.bundle` from Anomalies 2.0.3, in `BepInEx/plugins`

Everyone in the lobby needs the same setup.

## Settings

- `BepInEx/config/JesseOSteele.BeetleBulls.cfg`: `TakeOffBehaviour` is `HopOff` or `RideToOrbit`. Riders are not visible in orbit.
- The bull's own config: `RamDamage` and `RamLaunchForce` set how much a hit hurts and how far it throws you.

## Build

```sh
dotnet build -c Release
```

Copy `bin/Release/netstandard2.1/BeetleBulls.dll` into `BepInEx/plugins`.

## Licence

MIT, for this add-on only.
