# BeetleBulls

A Lethal Company mod that brings back Beetle Bulls: passive bulls made of metal that go about their own business.

**Status:** first draft with a round, rusty bull, simple walk animation, generated sounds and a bestiary entry. It builds, but has not been tested in game.

## Design

- Passive, giant rusty beetles with bull horns, about Eyeless Dog size
- Wander about their own business, drawn to bridges and the ship
- Never break bridges
- Can come aboard the ship
- At take-off: hops off (first), rides to orbit (later)
- When hit: a short charge that does light damage but knocks the player far, then calm again

## Settings

In `BepInEx/config/JesseOSteele.BeetleBulls.cfg`:

- `TakeOffBehaviour`: `HopOff` (default) or `RideToOrbit`. Riders are not visible in orbit; they reappear at the next moon.
- `SpawnWeight`: raise to `1000` while testing.

## Build and install

Needs the .NET SDK.

```sh
dotnet build -c Release
```

Install **BepInExPack** and **LethalLib** in your profile, then copy `bin/Release/netstandard2.1/BeetleBulls.dll` into its `BepInEx/plugins` folder.

## To do

- Test everything in game, including the bridge protection
- Replace the model built from basic shapes with a proper one

## Licence

MIT
