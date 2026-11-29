# Changelog

Versions follow `major.minor.patch`.

- **Major** — a break that existing profiles or an already published quest chain cannot absorb. Examples: changing a quest id that players can already have saved, removing a shipped item template, or replacing the campaign runtime.
- **Minor** — a new approved story beat, quest, ending, or feature that does not invalidate what a previous release already saved.
- **Patch** — corrections, documentation, and compatibility fixes that do not add story.

`0.1.0` is the first recorded version. It is the project foundation, not a playable campaign. Until a public release, clarifications to this foundation stay under `0.1.0` instead of spending a new number.

## 0.1.0

- Living docs: status rules, evidence ledger, compatibility policy, narrative constraints, approval register, research backlog, asset notes, and roadmap.
- Preliminary design filed as a draft. No quest, dialogue line, reward, or ending is approved.
- Server mod skeleton that loads on SPT 4.1 and registers no trader, quest, or item. Optional-mod adapters are empty and do not reference those mods.
- License set to All Rights Reserved. The statement and third-party notices are in `LICENSE`.
- `storyline-assort.md` started as the branching record. It has no quests yet.
- Trader portrait placed at `res/traders/janus.png` for the distributed mod folder. The server does not register it yet.
- Mod GUID set to `com.dark.bd.directorate`. Install folders are `SPT_Runtime/user/mods/BD-Directorate` and, for a future client plugin, `BepInEx/plugins/BD-Directorate`.
