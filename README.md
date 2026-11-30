# Black Division: Directorate

Standalone SPT narrative mod. `0.2.0` is one playable quest, Unsolicited Contact. Read `docs/00-status.md` before adding story or quests.

## Identity

| | |
|---|---|
| Display name | Black Division: Directorate |
| GUID | `com.dark.bd.directorate` |
| Server mod | `SPT_Runtime/user/mods/BD-Directorate` |
| Client plugin | `BepInEx/plugins/BD-Directorate` |

Both paths are relative to the SPT install root, the folder that contains `SPT_Runtime` and `BepInEx`. There is no client plugin in this repository yet. When one is added, it uses the same GUID and the `BD-Directorate` plugin folder. The assembly and C# namespace stay `BlackDivision.Directorate`.

Design target: SPT 4.1.6. The mod compiles against the SPT 4.1.0 NuGet packages so the assembly is not locked to one machine's server DLLs, and the metadata range is `~4.1.0`. `0.2.0` was played through on 4.1.6.

## What this repository is

- `docs/` — evidence, compatibility, narrative constraints, the approval register, research, assets, and the roadmap
- `docs/source/preliminary-design.md` — the original draft, still a draft
- `LICENSE` — All Rights Reserved, plus third-party notices
- `CHANGELOG.md` — `major.minor.patch` history
- `storyline-assort.md` — approved quest and branch record
- `src/` — C# server mod. It registers Janus, Unsolicited Contact, the dossier, the statement, the craft, and the plant zone.
- `db/` — quest, item, trader, loot, and recipe JSON consumed by WTT CommonLib.
- `tools/Marker/` — optional client utility for recording a world point. Not loaded by the server mod.
- `res/traders/janus.png` — Janus's portrait, served at `/files/trader/avatar/janus`.

WTT CommonLib `3.0.8` (`com.wtt.commonlib`) is a hard dependency and is referenced by the project. WTT Black Division is a required install even though this project does not use its bots or ids yet. Its 4.1.6 load is not verified, and it is not a compile reference. Manimals 1.0 Labs Office Backport is a required install for the campaign, because that room stays in use beyond Act I. It is not a compile reference. VisitAPI, the storyline backport, ISB, and Lotus stay optional and are not project references.

Removing this mod from a profile that has already saved Janus, the quest, or either item has not been tested. Do not treat removal as safe.

## License

All Rights Reserved. See `LICENSE`. That file does not allow shipping Battlestate or other mods' assets.
