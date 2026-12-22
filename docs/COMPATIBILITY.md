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

## Validation progress

The user-provided `LogOutput.log` confirms that BepInEx examined `ClaudeMod.dll`, loaded `Claude Mod 0.1.0`, and emitted its startup/configuration messages on Android ARM64. This confirms plugin loading, not gameplay integration.

The current 0.2.0 source adds an experimental Harmony probe for `MeetingHud.Start()`. Its successful compilation and runtime invocation still need confirmation. The next test is a private lobby: trigger one emergency meeting and check for `SONDA: MeetingHud.Start() foi chamado` in `LogOutput.log`.

Do not implement the trap's kill action until the meeting hook and caller identity can be verified against the exact game build. Any eventual gameplay action must be host-authoritative and restricted to a private test lobby; no anti-cheat, server-validation, or third-party-server bypasses.