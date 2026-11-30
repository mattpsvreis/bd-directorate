# Evidence ledger

Each row is one claim. "Verified" means a cited source supports that sentence. It does not approve using the claim in the campaign.

## Canonical Tarkov

| Claim | Status | Source |
|---|---|---|
| Black Division is depicted as a clandestine force associated with TerraGroup, including in the RAID series and related Tarkov material. | Research Required | Named in the preliminary draft. Primary pages, episodes, and item descriptions have not been quoted into this ledger yet. |
| Black Division's command structure, individual loyalties, mandate, and exact relationship to TerraGroup are public and settled. | Unverified | Do not treat this as fact. The draft itself says these points need primary sources. |
| Black Division has already collapsed, or every operative is loyal to TerraGroup. | Not a project claim | The draft forbids assuming this. |

## Third-party mods

| Claim | Status | Source |
|---|---|---|
| ISB and Aishi are fan-created material by Sam C-137, not Battlestate canon. | Verified as a project boundary | Preliminary draft. Exact characterization of Aishi still needs the current ISB documentation. |
| WTT Black Division [REDACTED] Home is a bot mod. Forge lists GUID `com.blackdiv.tacticaltoaster`, license MIT, source `https://github.com/TacticalToaster/BlackDiv`. | Verified against the Forge page on 2026-11-29 | https://forge.sp-tarkov.com/mod/2511/wtt-black-division-redacted-home — the same page advertised SPT 4.0.13, so 4.1.6 compatibility is not verified. |
| VisitAPI supplies visit dialogue, the retail story tab, profile variables, quest packs, zones, and optional 3D rooms. | Verified from the local readme | `C:\Users\Dark\Desktop\SPT MODS\VisitAPI\README.md` (framework about 1.3.x, SPT 4.1.x, client EFT 0.16.9). |
| The storyline backport is a VisitAPI content pack with no DLL. Release 1.2.0 in the local tree ports EFT 1.1 chapters: Tour, Falling Skies, The Labyrinth, Blue Fire, Accidental Witness (72 quests). It is marked WIP. | Verified from the local readme and `pack.json` | `C:\Users\Dark\Desktop\SPT MODS\Storyline-Backport` |
| That pack's tools and pack files are MIT. Quest text, images, models, and voice originate from Escape from Tarkov and are not this project's to redistribute. | Verified from that readme | Same README, license section. |
| Candidate ISB GUIDs `com.samc137.aishi` and `com.samc137.isbspecialforces` are current. | Research Required | Preliminary draft only. |
| Lotus exposes a stable API this mod can call. | Research Required | Not inspected. |

## Original proposals

Janus's callsign is approved (CHR-01). His role and the campaign premise are approved (CHR-02) as project fiction, not as a quoted canonical source. The six-act outline is approved only as a placeholder (ACT-01): names, order, and level bands are not final, and story milestones outrank level bands. Shadow War and the quest-name backlog stay unapproved until the register says otherwise. The External through Compartmentalized Asset tier names, and intelligence barters, are rejected (RWD-01). TRD-02's numeric loyalty levels are the approved placeholder. Endings A, B, C, and D are approved as dismantlement, exoneration, neutrality, and the ISB split. Ending C has no vanilla mapping yet. Ending D still needs reconciliation terms and coordination with ISB's author.

## Technical facts used for the skeleton

| Claim | Status | Source |
|---|---|---|
| SPT 4.1 server mods are C#. Items must be added before profiles load. Removing a mod that added traders, quests, or items can make an existing profile unsafe. | Verified | https://wiki.sp-tushonka.com/en/SPT_4x/Mod_Types and the SPT 4.1.3 server-change notes on item registration order. |
| WTT CommonLib can register BSG-shaped quest JSON, locales, icons, zones, and quest-unlocked assort. Invalid quest JSON prevents the mod from loading. | Verified as the library's documented behavior | https://github.com/WelcomeToTarkov/WTT-CommonLib/ — which build runs on SPT 4.1.6 is Research Required. |
| SPT 4.1.6's client generation does not include the 1.x story by itself. That story is the optional VisitAPI pack above. | Verified for this workspace's backport | Storyline-Backport README: target SPT 4.1 / EFT 0.16, content from EFT 1.1. |
| Unity 2022.3.43 is the engine version stated for EFT 0.16 and 1.1 room bundles. | Verified as that pack's pipeline note | Storyline-Backport README. It is not a completed original-item tutorial for this mod. |
