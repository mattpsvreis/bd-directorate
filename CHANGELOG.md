# Changelog

Versions follow `major.minor.patch`.

- **Major** — a break that existing profiles or an already published quest chain cannot absorb. Examples: changing a quest id that players can already have saved, removing a shipped item template, or replacing the campaign runtime.
- **Minor** — a new approved story beat, quest, ending, or feature that does not invalidate what a previous release already saved.
- **Patch** — corrections, documentation, and compatibility fixes that do not add story.

## 0.2.0

First playable quest, played through on SPT 4.1.6 with WTT CommonLib 3.0.8. The quest text, coordinates, and gates are in `storyline-assort.md`.

- Janus unlocks at level 10 when the dossier is in the stash. Loyalty 1, dollars only, no stock and no services.
- The quest is titled Prologue: Unsolicited Contact. Proof of Intent was folded into it. The dossier is the unlock, not an objective. The prologue is expected to gain one more quest; it is not written.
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
