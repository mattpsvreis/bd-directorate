# Changelog

Versions follow `major.minor.patch`.

- **Major** — a break that existing profiles or an already published quest chain cannot absorb. Examples: changing a quest id that players can already have saved, removing a shipped item template, or replacing the campaign runtime.
- **Minor** — a new approved story beat, quest, ending, or feature that does not invalidate what a previous release already saved.
- **Patch** — corrections, documentation, and compatibility fixes that do not add story.

## 0.2.0

Played from accept through turn-in on SPT 4.1.6 with WTT CommonLib 3.0.8.

- Janus is a locked trader. He unlocks at level 10 once the Black Division Communications Dossier is in the stash. The copy is marked found in raid when he unlocks. He stays at loyalty 1 until level 80, 15 reputation, and 100000 USD spent. He deals in dollars only. He has no stock, and he does not buy, repair, or insure.
- The dossier is loose loot on the Lab office desk at `-266.907, 4.938, -374.339`. It uses the base-game intelligence folder mesh, is 1×2, and spawns on every Labs raid until Unsolicited Contact is turned in. It cannot be sold on the flea or to traders.
- Unsolicited Contact is the only quest. Proof of Intent was folded into it. The task card is the player's read of the file. Accepting sends Janus's letter to his special comms frequency. The vanilla quest-mail modal did not open for him.
- Objectives are Intelligence Center level 1, a 120-second craft of the Statement of Intent from one printer paper and the dossier, and planting that statement under the sofa. The craft consumes the dossier. The plant consumes the statement. No extract is required after the plant. The dossier is not a quest objective.
- The statement uses the base-game slim diary mesh, is a normal stash item, and counts whether or not it is found in raid.
- Turn-in is Janus reinstating the channel, giving the callsign only, calling himself a high ranking operative of Black Division, and saying he may write again.
- Load success log: `[BLACK DIVISION: DIRECTORATE] Operative Janus, registered. PMC, identified. Knowledge base, updated.` The dossier spawn lines are debug logs.

## 0.1.0

- Living docs: status rules, evidence ledger, compatibility policy, narrative constraints, approval register, research backlog, asset notes, and roadmap.
- Preliminary design filed as a draft. Later acts, endings, and dialogue outside the approved quest are not approved.
- Server mod skeleton for SPT 4.1. Optional-mod adapters are empty and do not reference those mods.
- License set to All Rights Reserved. The statement and third-party notices are in `LICENSE`.
- Act I capture method is in `docs/08-act1-capture.md`. The live coordinates are the 0.2.0 ones.
- Trader portrait placed at `res/traders/janus.png`.
- `tools/Marker` is a separate client utility that writes the surface you aim at. It is not part of the campaign.
- Mod GUID set to `com.dark.bd.directorate`. Install folder is `SPT_Runtime/user/mods/BD-Directorate`.
