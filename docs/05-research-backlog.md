# Research backlog

The prologue answered the rows that blocked the first quests. The rest still block later work. Do not turn a guess into a quest condition.

| ID | Question | Why it blocks work | Status |
|---|---|---|---|
| R1 | Which WTT CommonLib build loads on SPT 4.1.6? Forge has advertised a 4.0.13 line; NuGet also shows 3.x. | The quest runtime cannot be referenced until this is known. | `3.0.8` loads and ran the prologue. Other lines are not tested. |
| R2 | Which WTT Content Backport build matches that CommonLib and this SPT version? | The ledger mesh is that mod's Rogue intel maps bundle. | `2.0.7` is the build on this 4.1.6 install, with CommonLib `3.0.8`. Played with Missing Inventory in `0.4.0`. Other builds are not tested. |
| R3 | What are the story-pack quest ids, in order, for each chapter, and which ids correspond to terminal outcomes? `variables/groups.json` has ids without names. | Ending C and story gates need a real map. | Research Required |
| R4 | After the player finishes a story ending, does that quest status remain on the profile so another mod can read it? | Gates that fire late depend on this. | Research Required |
| R5 | If a WTT quest condition names a quest id that is not in the database, does startup fail? | Optional story gates must not crash players who lack the story pack. | Research Required |
| R6 | Current ISB Aishi and ISB Special Forces package GUIDs, trader ids, and any public quest or bot ids. | Soft integration cannot guess ids. | Research Required |
| R7 | What Lotus actually exposes: quests, items, events, or nothing a server mod can see. | The side line stays optional until this is known. | Research Required |
| R8 | WTT Black Division bot role names on a 4.1.6 server, and whether referencing a missing role is safe. | The mod is a required install. Directorate does not reference its roles until this is known and a later row approves using them. | Research Required |
| R9 | Smallest original static item path: Blender export, Unity 2022.3.43 bundle, icon, WTT or SPT registration, on a clean SPT 4.1.6 profile. | No custom mesh until this is written as steps that have been tried. | Research Required |
| R10 | SPT quest condition types available through WTT for branches: previous quest, quest failure, counter, find item, trader standing, level. | Chapter gates and mutually exclusive endings need the ones that actually exist. | Research Required |
| R11 | Can a loose item spawn in the Labs office while Janus is locked? | The dossier has to exist before the trader does. | Yes. Spawn does not wait for the trader. |
| R12 | Can trader visibility, quest availability, and assortment access be gated separately? | Janus has to unlock without opening a shop. | Yes. He unlocks with no stock and no services. |
| R13 | Can a hideout recipe stay locked until the dossier is found, then unlock from a quest reward? | WTT recipes have a `locked` field. A production-scheme reward is not documented in the WTT readme. | Research Required |
| R14 | A hidden quest that completes when the dossier is extracted. | WTT has no pickup-starts-quest field, and Janus cannot give the quest that unlocks him. | Superseded by QST-00. The shipped quest is viewable. |
| R15 | Reserve loot marker for the inventory ledger. Directorate Marker: **Id** `bd-directorate-ledger`, **Kind** `loot`, **Location** `rezervbase`. Aim at the spot in the military administrative office. | Act I: Missing Inventory needs a desk point before the ledger can be found. | Done. Export is `docs/capture/act1-reserve-ledger.json`. Live point is in `storyline-assort.md`. The export's map label is `reserve`; the server id is `rezervbase`. |
| R16 | Inventory ledger item details for reserved id `674b10c0a1b2c3d4e5f60704`: name, short name, description, grid size, and which item to clone, or a custom mesh. | Find and plant target this id. | Done. Munitions Inventory Ledger. The short name matches the full name. It clones base item `6575a6ca8778e96ded05a802` and uses the Rogue intel maps bundle. |

Chapter presentation is RT-02. Asset steps are `docs/06-asset-pipeline.md`. VisitAPI image dialogue is RT-03 and is not scheduled.
