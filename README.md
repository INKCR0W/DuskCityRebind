# Dusk City Rebind

A keyboard key-rebinding mod for **Dusk City** (Unity 2022.3 / il2cpp), which ships without a
rebind option. Adds an in-game **F1** menu to remap the gameplay (`Game` action map) keys at
runtime via the Input System's binding-override API.

## How it works

The game drives all input through the new Input System's generated `GameInput`
(`InputActionAsset`). Rather than hooking il2cpp constructors (unreliable under Il2CppInterop),
the mod finds the live `InputActionAsset`s with `Resources.FindObjectsOfTypeAll` and applies
binding overrides directly, re-syncing on a short timer so assets created later are covered too.

Each menu row is a *logical key* that may drive several underlying bindings at once (e.g. the
left arrow feeds `Horizontal`, `Move`, `Left` and `DroneRace`), so a remap stays consistent
everywhere.

## Project layout

```
src/
 ├ Plugin.cs              composition root (BepInEx BasePlugin)
 ├ Bindings/
 │   ├ Rebindable.cs       logical key + binding targets (data model)
 │   ├ RebindCatalog.cs    the rebindable keys and their defaults
 │   ├ RebindStore.cs      current state + config-file persistence
 │   ├ BindingApplier.cs   Input System override application
 │   └ RebindService.cs    coordinator: locate assets, keep them in sync
 ├ Input/KeyCapture.cs     reads the pressed key from the Input System keyboard
 └ UI/RebindMenu.cs        injected MonoBehaviour: F1 overlay + cursor release
```

## Build

Requires the .NET SDK and a BepInEx 6 (IL2CPP) install of the game (so `BepInEx/core` and
`BepInEx/interop` exist). Set `<GameDir>` in `RebindPlugin.csproj` to the game folder, then:

```
dotnet build -c Release
```

Copy `bin/Release/DuskCityRebind.dll` into the game's `BepInEx/plugins/`.

## Usage

Launch the game and press **F1** to open the centered rebind menu. Click a row, then press the
new key. `Esc` cancels the current capture. Bindings persist to
`BepInEx/config/DuskCityRebind.cfg`.
