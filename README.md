# BeetleBulls

A Lethal Company mod that brings back Beetle Bulls: passive bulls made of metal that go about their own business.

**Status:** early skeleton. The plugin loads and logs a message. There are no bulls yet.

## Roadmap

1. Plugin loads in game
2. Placeholder bull spawns outdoors
3. Passive wandering behaviour
4. Metal model and animations
5. Sounds, scan node and bestiary entry

## Build

Needs the .NET SDK.

```sh
dotnet build -c Release
```

Copy `bin/Release/netstandard2.1/BeetleBulls.dll` into your profile's `BepInEx/plugins` folder.

## Licence

MIT
