# Black Division: Directorate

Standalone SPT narrative mod. `0.4.0` is the prologue plus Act I: Missing Inventory. Read `docs/00-status.md` before adding story or quests.

## Identity

| | |
|---|---|
| Display name | Black Division: Directorate |
| GUID | `com.dark.bd.directorate` |
| Server mod | `SPT_Runtime/user/mods/BD-Directorate` |
| Client plugin | `BepInEx/plugins/BD-Directorate` |

Both paths are relative to the SPT install root, the folder that contains `SPT_Runtime` and `BepInEx`. There is no client plugin in this repository yet. When one is added, it uses the same GUID and the `BD-Directorate` plugin folder. The assembly and C# namespace stay `BlackDivision.Directorate`.

Design target: SPT 4.1.6. The mod compiles against the SPT 4.1.0 NuGet packages so the assembly is not locked to one machine's server DLLs, and the metadata range is `~4.1.0`. `0.4.0` was played through on 4.1.6.

## What this repository is

- `storyline-assort.md` — the shipped quest
- `docs/04-approval-register.md` — what is decided
- `docs/02-compatibility.md` — which mods are required
- `db/` — quest, item, trader, loot, and recipe JSON
- `src/` — the server mod
- `tools/Marker/` — capture utility, not part of the campaign
- `docs/source/preliminary-design.md` — the draft. A line there is not approved.
- `docs/source/act1-narrative-reference.md` — the Act I working outline. The act is `Act I: New Acquaintances`. The first mission's title and premise are approved. The rest of that outline is Proposed.

Dependencies, and the warning about removing the mod from a used profile, are in `docs/02-compatibility.md`.

## License

All Rights Reserved. See `LICENSE`. That file does not allow shipping Battlestate or other mods' assets.
