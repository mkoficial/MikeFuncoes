# Android compatibility investigation

Date checked: 2026-12-22.

## Confirmed from the EriMods publisher repository

- The mobile update manifest identifies EriMods Celular **1.20.1**, dated **2026-12-08**.
- Its release notes say it is ready for Among Us **2026.12.1**.
- The mobile download page specifies Android 9+.
- The EriMods repository README says this repository contains published releases, the download page, and update manifests; it explicitly says the application source code is elsewhere.

Sources:
- https://github.com/ErikCarr/erimods
- https://github.com/ErikCarr/erimods/blob/main/atualizacao-erimods-celular.json
- https://github.com/ErikCarr/erimods/blob/main/celular.html

## What is not documented publicly

The public EriMods repository and mobile download page do not specify:
- a supported plugin SDK for Android;
- the exact BepInEx/Il2CppInterop build and ABI expected by EriMods;
- the plugin installation/import contract for third-party DLLs;
- a supported way to reference the Among Us game assemblies for this exact mobile build.

Therefore, a successful .NET build does not establish that the plugin can load in EriMods.

## Current project facts

- The project targets .NET 6 and references BepInEx Unity IL2CPP 6.0.0-be.794.
- The current Plugin.cs only registers configuration and logs startup. It does not implement gameplay behavior.
- The previous GitHub Actions run proves that this scaffold compiles. It does not prove Android runtime compatibility.

Upstream BepInEx describes IL2CPP support, but its published platform table does not list ARM as supported for Unity IL2CPP. EriMods may use a custom or modified runtime, so upstream documentation alone cannot settle compatibility:
- https://github.com/BepInEx/BepInEx

## Multiplayer boundary

Innersloth's official modding information distinguishes host-only and all-client mods. Host-only mods depend on host authority and still have limitations; gameplay modifications may require registration. Testing should happen in a private test lobby with participants aware of the mod. This project will not attempt to bypass anti-cheat, server validation, or the rules of a third-party server:
- https://github.com/Innersloth-LLC/AmongUsModdingInformation

## Next validation milestone

Before writing game-specific hooks, first verify a harmless no-op plugin on the exact Android installation:

1. Confirm that EriMods imports the DLL as a plugin (not merely as an arbitrary file).
2. Launch the game and check whether the plugin's startup log appears.
3. Capture the exact import result and any loader error/log shown by EriMods.

Only after that should the project reference game assemblies and implement the meeting-button interaction for a private test lobby. If EriMods does not expose a compatible plugin loader/API, this BepInEx scaffold must be replaced rather than patched by guesswork.