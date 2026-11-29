# Black Division: Directorate

Standalone SPT narrative mod. The campaign is not implemented. Read `docs/00-status.md` before adding story or quests.

## Identity

| | |
|---|---|
| Display name | Black Division: Directorate |
| GUID | `com.dark.bd.directorate` |
| Server mod | `SPT_Runtime/user/mods/BD-Directorate` |
| Client plugin | `BepInEx/plugins/BD-Directorate` |

Both paths are relative to the SPT install root, the folder that contains `SPT_Runtime` and `BepInEx`. There is no client plugin in this repository yet. When one is added, it uses the same GUID and the `BD-Directorate` plugin folder. The assembly and C# namespace stay `BlackDivision.Directorate`.

Design target: SPT 4.1.6. The skeleton compiles against the SPT 4.1.0 NuGet packages so the assembly is not locked to one machine's server DLLs, and the metadata range is `~4.1.0`. A load test on 4.1.6 is still open research.

## What this repository is

- `docs/` — evidence, compatibility, narrative constraints, the approval register, research, assets, and the roadmap
- `docs/source/preliminary-design.md` — the original draft, still a draft
- `LICENSE` — All Rights Reserved, plus third-party notices
- `CHANGELOG.md` — `major.minor.patch` history
- `storyline-assort.md` — approved quest and branch record
- `src/` — C# server mod that loads and does not register a trader, quests, or items
- `res/traders/janus.png` — trader portrait shipped with the mod. Not registered on the trader yet.

WTT CommonLib is the intended quest runtime for a later slice. It is not referenced yet, because the build that runs on SPT 4.1.6 is not confirmed. VisitAPI, the storyline backport, WTT Black Division, ISB, and Lotus stay optional and are not project references.

## License

All Rights Reserved. See `LICENSE`. That file does not allow shipping Battlestate or other mods' assets.
