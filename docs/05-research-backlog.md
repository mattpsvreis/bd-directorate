# Research backlog

`0.2.0` answered the rows that blocked the first quest. The rest still block later work. Do not turn a guess into a quest condition.

| ID | Question | Why it blocks work | Status |
|---|---|---|---|
| R1 | Which WTT CommonLib build loads on SPT 4.1.6? Forge has advertised a 4.0.13 line; NuGet also shows 3.x. | The quest runtime cannot be referenced until this is known. | `3.0.8` loads and ran `0.2.0`. Other lines are not tested. |
| R2 | Which WTT Content Backport build matches that CommonLib and this SPT version? | Only needed when an item template is absent from 0.16. | Research Required |
| R3 | What are the story-pack quest ids, in order, for each chapter, and which ids correspond to terminal outcomes? `variables/groups.json` has ids without names. | Ending C and story gates need a real map. | Research Required |
| R4 | After the player finishes a story ending, does that quest status remain on the profile so another mod can read it? | Gates that fire late depend on this. | Research Required |
| R5 | If a WTT quest condition names a quest id that is not in the database, does startup fail? | Optional story gates must not crash players who lack the story pack. | Research Required |
| R6 | Current ISB Aishi and ISB Special Forces package GUIDs, trader ids, and any public quest or bot ids. | Soft integration cannot guess ids. | Research Required |
| R7 | What Lotus actually exposes: quests, items, events, or nothing a server mod can see. | The side line stays optional until this is known. | Research Required |
| R8 | WTT Black Division bot role names on a 4.1.6 server, and whether referencing a missing role is safe. | The mod is a required install. Directorate does not reference its roles until this is known and a later row approves using them. | Research Required |
| R9 | Smallest original static item path: Blender export, Unity 2022.3.43 bundle, icon, WTT or SPT registration, on a clean SPT 4.1.6 profile. | No custom mesh until this is written as steps that have been tried. | Research Required |
| R10 | SPT quest condition types available through WTT for branches: previous quest, quest failure, counter, find item, trader standing, level. | Chapter gates and mutually exclusive endings need the ones that actually exist. | Research Required |
| R11 | Can a loose item spawn in the Labs office while Janus is locked? | Unsolicited Contact starts from the dossier, before the trader exists. | Yes. The desk spawn is injected after loot generation and does not wait for the trader. |
| R12 | Can trader visibility, quest availability, and assortment access be gated separately? | Janus unlocks with an empty assortment and no services. Unsolicited Contact pays no reputation. | Yes for this quest. He unlocks before turn-in and still does not buy, sell, repair, or insure. |
| R13 | Can a hideout recipe stay locked until the dossier is found, then unlock from a quest reward? | WTT recipes have a `locked` field. A production-scheme reward is not documented in the WTT readme. | Research Required |
| R14 | Hidden Unsolicited Contact: added to the player, absent from the task screen, dossier spawn only after level 10 and one survived `laboratory` raid, completion on extract. | VisitAPI `startOnItems` is not the chosen runtime. WTT quest JSON has no pickup-starts-quest field, and Janus cannot give the quest that unlocks Janus. | Superseded. The shipped quest is viewable. The dossier in stash unlocks Janus. The quest finishes on the plant and turn-in. |

## Chapter UI without visits

The retail STORY tab, journal, and visit button are VisitAPI features. This project does not use them yet.

What WTT quests can do without that UI: a trader task list, quest icons, descriptions that name the act, chains that require an earlier quest, and success or fail branches. That is the chapter structure until a later approval says otherwise.

VisitAPI can also play dialogue over an image or video without a 3D room. That is recorded so it is not forgotten. It is not scheduled.

## Asset tools not yet chosen

Blender, Unity 2022.3.43, and the bundle steps in `docs/06-asset-pipeline.md` are research targets. Installing them is not part of the foundation.
