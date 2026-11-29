# Research backlog

Do these before a vertical slice. Record results in the evidence ledger. Do not turn a guess into a quest condition.

| ID | Question | Why it blocks work | Status |
|---|---|---|---|
| R1 | Which WTT CommonLib build loads on SPT 4.1.6? Forge has advertised a 4.0.13 line; NuGet also shows 3.x. | The quest runtime cannot be referenced until this is known. | Research Required |
| R2 | Which WTT Content Backport build matches that CommonLib and this SPT version? | Only needed when an item template is absent from 0.16. | Research Required |
| R3 | What are the story-pack quest ids, in order, for each chapter, and which ids correspond to terminal outcomes? `variables/groups.json` has ids without names. | Ending C and story gates need a real map. | Research Required |
| R4 | After the player finishes a story ending, does that quest status remain on the profile so another mod can read it? | Gates that fire late depend on this. | Research Required |
| R5 | If a WTT quest condition names a quest id that is not in the database, does startup fail? | Optional story gates must not crash players who lack the story pack. | Research Required |
| R6 | Current ISB Aishi and ISB Special Forces package GUIDs, trader ids, and any public quest or bot ids. | Soft integration cannot guess ids. | Research Required |
| R7 | What Lotus actually exposes: quests, items, events, or nothing a server mod can see. | The side line stays optional until this is known. | Research Required |
| R8 | WTT Black Division bot role names on a 4.1.6 server, and whether referencing a missing role is safe. | Optional combat objectives. | Research Required |
| R9 | Smallest original static item path: Blender export, Unity 2022.3.43 bundle, icon, WTT or SPT registration, on a clean SPT 4.1.6 profile. | No custom mesh until this is written as steps that have been tried. | Research Required |
| R10 | SPT quest condition types available through WTT for branches: previous quest, quest failure, counter, find item, trader standing, level. | Chapter gates and mutually exclusive endings need the ones that actually exist. | Research Required |

## Chapter UI without visits

The retail STORY tab, journal, and visit button are VisitAPI features. This project does not use them yet.

What WTT quests can do without that UI: a trader task list, quest icons, descriptions that name the act, chains that require an earlier quest, and success or fail branches. That is the chapter structure until a later approval says otherwise.

VisitAPI can also play dialogue over an image or video without a 3D room. That is recorded so it is not forgotten. It is not scheduled.

## Asset tools not yet chosen

Blender, Unity 2022.3.43, and the bundle steps in `docs/06-asset-pipeline.md` are research targets. Installing them is not part of the foundation.
