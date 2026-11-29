# Compatibility

## Policy

Directorate must be playable as its own campaign. Optional mods may add scenes later. They do not fill holes in the core story.

| Mod | Relationship | Project reference |
|---|---|---|
| WTT CommonLib | Intended hard dependency of a future quest vertical slice, after a version load test. Not referenced by the skeleton. | None yet |
| WTT Content Backport | Hard only if a future item template does not exist on the 0.16 database. | None |
| VisitAPI | Optional on the player's install. Supplies the 1.x story and, if ever approved, visit dialogue. | None |
| Storyline backport | Optional content pack for VisitAPI. Unfinished. Read its quest status later only when those quests exist. Do not edit its files. | None |
| WTT Black Division [REDACTED] | Optional bots and faction encounters. | None |
| ISB Aishi | Optional narrative integration. | None |
| ISB Special Forces | Optional bots and intelligence objectives. | None |
| Lotus | Optional side line, not required for endings A–C. | None |

Do not take a compile-time dependency on VisitAPI, ISB, Lotus, or Black Division. Detect presence later by mod metadata or by database records, and degrade when they are missing. A mod being installed does not prove a particular item id, bot id, or API exists.

Do not edit vanilla quests, vanilla ending logic, or another author's quests, trader, or lore.

## Story gates

SPT 4.1.6 does not ship the 1.0 story inside the base server. Players see that story when VisitAPI and the story pack are installed. A future gate may look at profile quest status for known story quest ids. If those ids are absent, Directorate continues on its own chain. Missing optional mods must not crash startup.

Whether a WTT quest condition that names a missing quest id is safe is Research Required. Do not add that condition until the spike says so.

## Profile warning

Server mods that add traders, quests, or items are often unsafe to remove from a profile that already saved them. This skeleton adds none of those. The moment a later build does, the README and this file must say so, and removal must be tested before anyone is told it is safe.

## Combination matrix

"Core" means Directorate plus the future WTT dependency only. Other cells are planned behavior, not implemented behavior.

| Install | Planned experience |
|---|---|
| Core | Full campaign and endings A, B, and C, once those endings are approved and built. |
| Core + story pack | Same campaign, with optional gates that observe story quest completion. Vanilla endings stay untouched. |
| Core + WTT Black Division | Extra faction objectives where that mod's ids are confirmed. |
| Core + ISB Aishi and/or Special Forces | Optional scenes. Ending D stays unavailable until separately approved. |
| Core + Lotus | Optional side line only. |
| Story pack or ISB without Directorate | Unchanged. This mod does not patch them. |

## Load order

No load-order dependency is declared in the skeleton. When WTT is referenced, its GUID and version range will be recorded here after the version spike.
