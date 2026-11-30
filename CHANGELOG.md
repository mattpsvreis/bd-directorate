# Changelog

Versions follow `major.minor.patch`.

- **Major** — a break that existing profiles or an already published quest chain cannot absorb. Examples: changing a quest id that players can already have saved, removing a shipped item template, or replacing the campaign runtime.
- **Minor** — a new approved story beat, quest, ending, or feature that does not invalidate what a previous release already saved.
- **Patch** — corrections, documentation, and compatibility fixes that do not add story.

## 0.4.0

Act I: Missing Inventory, played through on the same SPT 4.1.6 setup. Quest id `674b10c0a1b2c3d4e5f60714`. Text is in `storyline-assort.md`. It can be accepted after Secure Line.

- Accept and success text are Janus's. Reward is +0.05 standing with him.
- The plant reuses the Labs sofa from Unsolicited Contact.
- The ledger spawns on the Reserve desk at `-163.974, 0.422, 34.387` only while the quest is accepted. The server map id is `rezervbase`. The point is part of the map's loose loot, and the raid removes it unless the quest is accepted.
- Munitions Inventory Ledger, `674b10c0a1b2c3d4e5f60704`. The grid label is the same as the full name. It clones base item `6575a6ca8778e96ded05a802` and uses the Rogue intel maps bundle from WTT Content Backport `2.0.7`. Content Backport is required for that mesh.
- Quest loot is a row in `QuestSpawns` and a forced spawn file. `QuestLoot` keeps that point while the row's rule says it should be there, and removes it otherwise. The dossier, the radio, and the ledger share that path. A later quest adds a row.

## 0.3.0

Second quest, played through on the same SPT 4.1.6 setup. Text is in `storyline-assort.md`.

- Prologue: Secure Line. The Modified COFDM Radio Communicator spawns on the dossier desk only while the quest is accepted. It uses the military transmitter mesh and the `quest2` thumbnail.
- The radio is laid flat on the desk.

## 0.2.0

First playable quest, played through on SPT 4.1.6 with WTT CommonLib 3.0.8. The quest text, coordinates, and gates are in `storyline-assort.md`.

- Janus unlocks at level 10 when the dossier is in the stash. Loyalty 1, dollars only, no stock and no services.
- Prologue: Unsolicited Contact. Proof of Intent was folded into it. The dossier is the unlock, not an objective.
- Intelligence Center level 1, craft the statement, plant it under the sofa. The craft consumes the dossier. The plant consumes the statement.
- Accepting mails Janus's letter. The vanilla quest-mail modal did not open for him.

## 0.1.0

- Living docs: status rules, evidence ledger, compatibility policy, narrative constraints, approval register, research backlog, asset notes, and roadmap.
- Preliminary design filed as a draft. Later acts, endings, and dialogue outside the approved quest are not approved.
- Server mod skeleton for SPT 4.1. Optional-mod adapters are empty and do not reference those mods.
- License set to All Rights Reserved. The statement and third-party notices are in `LICENSE`.
- Act I capture method is in `docs/08-act1-capture.md`. The live coordinates are the 0.2.0 ones.
- Trader portrait placed at `res/traders/janus.png`.
- `tools/Marker` is a separate client utility that writes the surface you aim at. It is not part of the campaign.
- Mod GUID set to `com.dark.bd.directorate`. Install folder is `SPT_Runtime/user/mods/BD-Directorate`.
