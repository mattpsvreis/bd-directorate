# Compatibility

## Policy

Directorate must be playable as its own campaign. Optional mods may add scenes later. They do not fill holes in the core story.

| Mod | Relationship | Project reference |
|---|---|---|
| WTT CommonLib | Hard dependency. `com.wtt.commonlib` `~3.0.8`. Loaded and played on SPT 4.1.6. | Project reference |
| WTT Content Backport | Hard only if a future item template does not exist on the 0.16 database. | None |
| VisitAPI | Optional on the player's install. Supplies the 1.x story and, if ever approved, visit dialogue. | None |
| Storyline backport | Optional content pack for VisitAPI. Unfinished. Read its quest status later only when those quests exist. Do not edit its files. | None |
| WTT Black Division [REDACTED] | Required install. Unused until a later row approves bots or ids. 4.1.6 compatibility is not verified. Not a compile reference. | None |
| ISB Aishi | Optional narrative integration. | None |
| ISB Special Forces | Optional bots and intelligence objectives. | None |
| Lotus | Optional side line, not required for endings A–C. | None |
| Manimals 1.0 Labs Office Backport | Hard dependency for the campaign. The Act I sofa plant and dossier spawn are in that room, and later quests are expected to use it again. Not a compile reference. | None |

Do not take a compile-time dependency on VisitAPI, ISB, Lotus, or Black Division. Detect optional mods later by mod metadata or by database records, and degrade when they are missing. Black Division must be installed even while Directorate does not use it. A mod being installed does not prove a particular item id, bot id, or API exists.

Do not edit vanilla quests, vanilla ending logic, or another author's quests, trader, or lore.

## Story gates

SPT 4.1.6 does not ship the 1.0 story inside the base server. Players see that story when VisitAPI and the story pack are installed. A future gate may look at profile quest status for known story quest ids. If those ids are absent, Directorate continues on its own chain. Missing optional mods must not crash startup.

Whether a WTT quest condition that names a missing quest id is safe is Research Required. Do not add that condition until the spike says so.

## Profile warning

`0.2.0` adds Janus, Unsolicited Contact, the dossier, and the statement. Removing the mod from a profile that has saved them has not been tested. Do not treat removal as safe.

## Combination matrix

"Core" means Directorate, WTT CommonLib 3.0.8, a required WTT Black Division install, and the Manimals Labs office backport. The played slice is Unsolicited Contact. Later cells are planned, not built.

| Install | Planned experience |
|---|---|
| Core | Full campaign and endings A, B, and C, once those endings are approved and built. WTT Black Division is installed and unused until a later row approves its bots or ids. The Manimals Labs office is required. |
| Without the Manimals office | The campaign is not playable. Act I cannot be completed, and later quests that use that room cannot be completed. |
| Core + story pack | Same campaign, with optional gates that observe story quest completion. Vanilla endings stay untouched. |
| Core + ISB Aishi and/or Special Forces | Optional scenes. Ending D's split is approved and stays unavailable until reconciliation terms and author coordination are done. |
| Core + Lotus | Optional side line only. |
| Story pack or ISB without Directorate | Unchanged. This mod does not patch them. |

## Load order

`package.json` and `ModMetadata` declare `com.wtt.commonlib` `~3.0.8`. WTT must load before Directorate registers quests and items.
