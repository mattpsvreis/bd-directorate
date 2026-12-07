# Third-party content and dependencies

Black Division: Directorate is an original campaign for SPT. Its own text, code, and documentation are All Rights Reserved. See `LICENSE`.

This file records what the mod uses that it does not own, and the rights that apply to each part. It does not grant those rights, and it does not claim them.

Versions below are the ones this release (0.13.0) was built and tested against. A later install may use a newer build of the same dependency. The license is the one published by that project.

## Escape from Tarkov

**Owner:** Battlestate Games.
**Rights:** All rights reserved. Directorate is not affiliated with Battlestate Games, and it is not an official product.

The mod runs inside Escape from Tarkov through SPT. It does not redistribute the game. It does use the game's world:

- Locations: Customs, Woods, Shoreline, Interchange, Reserve, Lighthouse, Streets of Tarkov, Ground Zero, and The Laboratory.
- Traders Fence (`579dc571d53a0658a154fbec`) and Mechanic (`5a7c2eca46aef81a7ca2145d`) receive one quest each. Their names, roles, and portraits stay Battlestate's. The quest text and the two quest images are written for this campaign.
- Names and marks that already belong to the game, including TerraGroup, Black Division, Norvinsk, and Labs, stay Battlestate's wherever this campaign uses them.
- Item meshes, icons, and sounds come from the installed game or from a backport mod. This repository ships a prefab path, not the bundle. The Munitions Inventory Ledger points its mesh at the game's Intelligence bundle, `assets/content/items/barter/item_barter_info_maps/item_barter_info_maps.bundle`.

The images in `db/trader/avatar.png`, `db/CustomQuests/**/Images/`, and `res/questing/thumbnails/` are files made for this mod. They are not vanilla trader portraits or vanilla quest art. Marks and names from the game that appear in them remain Battlestate's.

### Cloned item templates

Custom items in `db/CustomItems/quest-items.json` are clones of existing templates. The clone copies the mesh and base data. The new name and description are this campaign's, except the Item case clone, which keeps the vanilla name and description. The templates themselves are not copied into this repository.

| Campaign item | Cloned template | Template id |
| --- | --- | --- |
| Black Division Communications Dossier | Military documents #1 | `60915994c49cf53e4772cc38` |
| Statement of Intent | Slim diary | `590c651286f7741e566b6461` |
| Modified COFDM Radio Communicator | Military COFDM Wireless Signal Transmitter | `5c052f6886f7746b1e3db148` |
| Munitions Inventory Ledger | TerraGroup scientist's hard drive | `6575a6ca8778e96ded05a802` |
| Item case | Item case | `59fb042886f7746c5005a7b2` |
| Note with Shipping Information | Note with code word Heartbeat | `675aab0d6b6addc02a08f097` |
| Logistics Transfer Order | TerraGroup "Blue Folders" materials | `6389c8c5dbfd5e4b95197e6b` |
| Information Flash Drive | Secure Flash drive | `590c621186f774138d11ea29` |
| Data Storage Device | Military flash drive | `62a0a16d0b9d3c46de5b6e97` |
| Data Storage Device with Restricted Intelligence | Military flash drive | `62a0a16d0b9d3c46de5b6e97` |

The scientist's hard drive and the Heartbeat note are not in the SPT 4.1 item database by themselves. They are present when WTT Content Backport is installed. That is why the backport is required.

### Items the quests ask for, and do not clone

A Small Favor asks the player to hand Mechanic items that already exist in the game: Weapon parts (`5d1c819a86f774771b0acd6c`), a screwdriver (`590c2d8786f774245b1f03f3`), Metal spare parts (`61bf7b6302b3924be92fa8c3`), WD-40 (400ml) (`590c5c9f86f77477c91c36e7`), and FireKlean gun lube (`5bc9b355d4351e6d1509862a`). Those items, their names, and their product marks stay with their owners. WD-40 is a trademark of the WD-40 Company. This mod does not ship those items.

The Statement of Intent craft consumes Printer paper (`577e1c9d2459773cd707c525`), a vanilla item.

## Required dependencies

These are installed beside Directorate. None of them are packed into this repository. The server project references SPT and WTT-ServerCommonLib with `PrivateAssets` and `ExcludeAssets=runtime`, so those assemblies are not copied into the build output.

| Dependency | Version | GUID or package | What this mod uses it for | Rights |
| --- | --- | --- | --- | --- |
| SPT | ~4.1, tested on 4.1.6 | `SPTarkov.Server.Core`, `SPTarkov.DI`, `SPTarkov.Common`, `SPTarkov.Reflection` 4.1.0 | Server the mod is compiled against and runs on | [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode.txt). Copyright Single Player Tarkov. Source: https://github.com/sp-tarkov/server-csharp |
| WTT CommonLib | >=3.0.8 | `com.wtt.commonlib`, package `WTT-ServerCommonLib` 3.0.8 | Custom quests, items, zones, loot spawns, and the hideout recipe | MIT, as listed for 3.0.8 on The Forge and published from https://github.com/WelcomeToTarkov/WTT-CommonLib. The project asks that the mod be required as a dependency and not included in another release. This repository follows that. |
| WTT Content Backport | >=2.0.7 | `com.wtt.contentbackport` | Item templates the ledger and the shipping note are cloned from | MIT for the mod, as listed for 2.0.7 on The Forge. Source: https://github.com/WelcomeToThursday/WTT-Backport. The backported meshes and item data remain Battlestate's. This repository does not include that mod. |
| Manimal's 1.0 Labs Office Backport | >=2.0.1 | `com.manimal.labsboiler` | The Laboratory Manager's Office used by the prologue | MIT for the mod, as listed for 2.0.1 on The Forge. Source: https://github.com/danauraborealis/ManimalLabs. The office is a backport of Battlestate's Laboratory. This repository does not include the map. That mod also requires UnityToolkit, which is its dependency, not one this repository references. |

SPT's CC BY-NC-SA 4.0 license requires attribution, limits the licensed material to non-commercial use, and requires adaptations of that material to stay under the same license. Directorate's own code stays under `LICENSE`. That license does not relicense SPT, and this mod is not an SPT release.

## Client plugin

`tools/Marker` builds `BlackDivision.Directorate.dll`. It is the transfer client installed to `BepInEx/plugins/BD-Directorate`. Its project references the libraries below with `Private=false`. The plugin does not ship them. They stay in the SPT and game install it is compiled against.

| Library | Rights |
| --- | --- |
| BepInEx | LGPL-2.1. https://github.com/BepInEx/BepInEx. The plugin links to it. It is not a copy of BepInEx. |
| 0Harmony | MIT. Harmony, copyright 2017 Andreas Pardeike. The copy in an SPT install is HarmonyX, as shipped by BepInEx. |
| spt-common | SPT client assembly. Copyright SPT. Not included here, and not relicensed by this mod. |
| Assembly-CSharp, Comfort | Escape from Tarkov game assemblies. Battlestate Games. Not included here. |
| UnityEngine and its modules | Unity runtime shipped with the game. Unity Technologies. Not included here. |
| Newtonsoft.Json | MIT. Copyright James Newton-King. The copy used is the one shipped with the game. |
| Sirenix.Serialization | Shipped with the game client. Sirenix. Not included here. |

## Named for later, not used in 0.13.0

The README lists these for future acts. The types under `src/Compatibility/` do not reference their assemblies, and this repository does not ship their quests, dialogue, models, or bots. Their own licenses apply if a later version links or copies anything from them. Copying their content still needs an entry in this file for the version, the files taken, and the license that applied.

| Project | Status recorded here |
| --- | --- |
| WTT Black Division, by TacticalToaster and contributors | Optional later encounters. The Forge page listed the mod as MIT on 2026-11-29. Bot data and assets still need a per-asset check before any reuse. |
| VisitAPI, by TricolourSky | Not a compile reference. |
| EFT storyline backport, by TricolourSky | Not shipped. Its tools are MIT. The packed story text, images, models, and voice are from Escape from Tarkov. Do not vendor that pack. |
| ISB Aishi and ISB Special Forces, by Sam C-137 | Optional later quests and encounters. Characters and quests stay theirs. |
| Lotus | Optional later quests. Not inspected for this release. |

## What this repository does ship

Original campaign text, quest configuration, the transfer and gating code, the marker and transfer plugin, the Janus portrait, and the quest images made for this campaign. Those are covered by `LICENSE`, except for the third-party names, templates, and libraries identified above.
