# Black Division: Directorate

A quest mod for SPT 4.1. It adds Janus, a Black Division contact, and an original campaign played from his task list. The campaign does not replace Escape from Tarkov's story, and it does not change vanilla quests or endings.

Janus does not run a shop. The work he offers is the mod. The early campaign is how a PMC gets his attention. The aim of the story is the relationship that follows: what Black Division is doing in Tarkov, what Janus will ask for, and what the player is willing to do about either. This version is the prologue and the opening of Act I. Later acts are not included.

`0.13.0` was built for SPT 4.1.6. The project compiles against the SPT 4.1.0 packages, and the supported server range is `~4.1.0`.

## Install

| | |
|---|---|
| GUID | `com.dark.bd.directorate` |
| Folder | `SPT_Runtime/user/mods/BD-Directorate` |

The folder is relative to the SPT install, next to `SPT_Runtime` and `BepInEx`. Building this project also installs the client plugin at `BepInEx/plugins/BD-Directorate`. That plugin runs the terminal transfer and the marker.

Load WTT CommonLib before this mod. The other required mods below have to be installed as well. The mod still starts if an optional mod is missing.

## Required mods

| Mod | Why it is required |
|---|---|
| WTT CommonLib `~3.0.8` | Quest, item, and zone loading |
| WTT Content Backport `~2.0.7` | A quest item uses one of its models |
| WTT Black Division | Installed alongside this campaign. This version does not use its bots |
| Manimals' 1.0 Labs office backport | One campaign location is that room |

## Optional mods

VisitAPI and its story pack, ISB Aishi, ISB Special Forces, and Lotus can sit beside this mod. They are not required to play the campaign, and this mod does not change their files.

## Profiles

Removing the mod from a profile that already has its quests has not been tested. Treat a profile that has started the campaign as one that should keep the mod installed.

## License

All Rights Reserved. See `LICENSE`. That file does not allow shipping Battlestate or other mods' assets.

Changes between versions are in `CHANGELOG.md`.
