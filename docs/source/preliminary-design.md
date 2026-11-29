# Black Division: Directorate

> **Status: Draft.** This file is the preliminary design copied into the repository so the living docs have a source. It is not an approved specification. Quest names, dialogue, endings, levels, and technical guesses in this file stay Proposed or Research Required until the approval register says otherwise. See `docs/00-status.md`.

## Preliminary narrative and technical design

**Status:** Draft / subject to granular author approval  
**Target:** SPT 4.1.6; Escape from Tarkov 1.0 narrative  
**Working trader name:** Janus  
**Working campaign name:** Continuity Protocol  
**Optional ISB campaign:** Shadow War

## 1. Vision

Create a standalone Black Division narrative expansion, not merely a trader or equipment pack. Janus is the player's entry point into a gradual discovery of Black Division, its relationship with TerraGroup, its personnel, operations, institutional interests and possible future. The campaign runs alongside vanilla 1.0 story progression and offers meaningful choices and distinct endings exclusively concerning Black Division. Never edit vanilla quests or endings. Observe vanilla progression and decisions through supported mechanisms, then gate custom content accordingly.

The player should initially know little about the organization. Revelations must be earned through quests, evidence and dialogue, with information disclosed in a coherent order even where branches diverge. Avoid exposition dumps and generic kill/fetch padding. The campaign must be complete without third-party mods; optional integrations should enrich it rather than supply missing core content.

## 2. Evidence and lore boundaries

- **Canonical:** Black Division is a clandestine force associated with TerraGroup, depicted in RAID and other Tarkov material. Its exact command structure, individual loyalties, mandate and organizational relationship to TerraGroup require primary-source verification. Do not assume every operative is blindly loyal.
- **Third-party lore:** ISB (Intelligence Support Bureau) is a fan-created USEC-derived organization. Aishi is presented as a senior ISB commander; its separation from USEC and opposition to TerraGroup are useful narrative contrasts. Verify exact details against the author's current documentation.
- **Original proposed lore:** Janus, Directorate, all quest concepts, organizational titles, motivations and four endings below are new fan-created material, not official canon. No claim that Black Division canonically has already collapsed is intended.
- **Technical assumptions:** No SPT story hooks, mod APIs, asset pipelines, GUIDs or compatibility behaviors have been validated for this document. Research before implementation.

References to inspect:

- https://sp-mod.com/mod/2478/isb-aishi
- https://sp-mod.com/mod/2485/isb-special-forces
- https://github.com/Sam-C-137/ISB-Aishi
- Official EFT 1.0 story, RAID series, Black Division and Blackout material; current SPT source and documentation; WTT Black Division documentation.

## 3. Character: Janus

Proposed active Black Division officer with operational autonomy, specializing in counterintelligence, asset recovery and procurement. His exact rank, identity, nationality and title remain undecided. He employs independent PMCs because they are deniable, economical and outside the formal chain of command. He may serve corporate objectives while pursuing personal leverage; the extent of his loyalty should remain ambiguous until the narrative earns its resolution.

Janus should be cold, articulate, pragmatic and transactional, not a caricatured villain. He is not necessarily a deserter. His access to restricted assets makes him a credible trader, but trading is subordinate to the narrative.

Sample dialogue (unapproved):

> TerraGroup is a corporation, not a religion. Never confuse employment with devotion.

> You are not Black Division. Do not mistake our arrangement for diplomatic immunity.

Compartmentalization explains why Black Division bots may remain hostile even while the player works with Janus. Do not globally alter AI allegiance by default.

Alternative callsigns: Overseer, Null, Handler, Warden, Cipher, Obsidian, Sable, Meridian. Alternative project titles: Black Division: JANUS, Continuity, Zero Protocol, Eclipse, Deniable Assets.

## 4. Four provisional endings

These are author-defined high-level goals; exact conditions, quest sequences, consequences and dialogue remain unapproved.

| Ending | Outcome | Design constraints |
|---|---|---|
| A — Dismantlement | Player dismantles Black Division as a structured organization. | Surviving operators and Blackout encounters can be interpreted as remnants without a functioning central command. Preserve encounters where appropriate. Determine Janus's fate through review. |
| B — Exoneration / insulation | Player helps Black Division secure documentary protection from direct exposure, even if TerraGroup is exposed in the best vanilla ending. | Unlock the highest-end exclusive Black Division gear. Distinguish documentary insulation from actual moral or legal innocence; decide whether evidence is genuine, selective or manipulated. |
| C — Neutrality | Player declines to determine Black Division's fate independently. Its outcome follows TerraGroup's vanilla outcome. | Most Tarkov-like default resolution; define a mapping for every relevant vanilla ending rather than assuming one universal outcome. |
| D — Secret integration | Black Division is reorganized and integrated into ISB. | Optional ISB-dependent secret route; exact availability, leadership, reconciliation, vetting and political consequences require approval and ideally coordination with ISB's author. |

### Branching principles

- Choices must have understandable stakes without spoiling every downstream consequence.
- Separate knowledge progression from allegiance progression. Learning the truth need not commit the player to a faction.
- Use evidence, commitments, relationships and irreversible decisions as gates; avoid relying exclusively on trader reputation or arbitrary level thresholds.
- A, B and C must remain available in the standalone experience subject to player choices. D is provisionally integration-only; do not advertise it as a required standalone ending.
- Permit early cooperation with multiple traders; late commitments may close incompatible branches. Earlier suggested unrestricted/consequential/exclusive modes are optional ideas, not requirements, and must not undermine authored consequences.
- Do not change the vanilla ending itself. Verify whether vanilla terminal states permit subsequent play and design custom resolution timing accordingly.
- Define what happens when players abandon the campaign, skip optional evidence, remove ISB, or reach vanilla milestones before starting the mod.

## 5. Preliminary campaign structure

All act names, levels and quest concepts are placeholders. Vanilla narrative milestones should take precedence over arbitrary level ranges.

| Act | Proposed purpose | Earlier illustrative levels |
|---|---|---|
| I — Deniable Assets | Establish contact, recover communications and documents, discover the existence of deeper corporate operations. | 10–20 |
| II — Corporate Liability | Investigate compromised personnel, research records and unauthorized asset distribution. | 20–30 |
| III — Compartmentalization | Discover Black Division's relationship to TerraGroup, internal factions and competing agendas. | 30–40 |
| IV — Continuity Protocol | Uncover contingency plans, classified research and the organization's potential future. | 40–50 |
| V — Conflict of Interest | Evaluate evidence, Janus's intentions and competing outcomes; commit to or reject consequential paths. | 50–60 |
| VI — Executive Privilege | Resolve the chosen branch and deliver ending-specific consequences. | 60+ |

### Quest concept backlog (not approved quests)

- Deniable Assets — establish reliability.
- Corporate Liability — recover compromising corporate records.
- Off the Books — recover an unregistered shipment.
- Compartmentalization — investigate internal discrepancies.
- Internal Affairs — discover competing corporate interests.
- Black Ledger — recover clandestine financial records.
- Plausible Deniability — investigate a compromised operation.
- Continuity Protocol — secure classified research.
- Conflict of Interest — confront incompatible interests.
- Two Faces — reveal Janus's independent agenda, if approved.
- Executive Privilege — access restricted assets, subject to ending.
- Beyond the Black — explore the organization's future.

For every quest, review title, narrative purpose, prerequisites, vanilla milestone, objectives, locations, evidence, dialogue, failure/alternative conditions, branch effects, rewards, dependencies, implementation feasibility and testing. No quest is approved merely because it appears here.

## 6. ISB and optional integrations

ISB should be a competing intelligence organization with its own motives, not simply a stronger enemy. Aishi seeks answers and accountability; Janus seeks control of information and institutional survival (proposed contrast, verify ISB characterization). Avoid a power-creep contest. Respect the other author's characters and avoid unilateral changes to their quests, trader or lore.

| Installation | Proposed experience |
|---|---|
| Directorate only | Complete core campaign and endings A/B/C |
| WTT Black Division | Additional faction encounters and objectives where supported |
| ISB Aishi | Optional narrative and trader-related interactions |
| ISB Special Forces | Additional faction combat and intelligence objectives, where supported |
| Compatible ISB stack | Shadow War and potential secret ending D |

Shadow War concept backlog: Ghosts of USEC, The Aishi Dossier, Former Associates, The Defectors, Counterintelligence, Unauthorized Disclosure, Enemy of My Enemy, Parallel Agendas, Mutually Assured Destruction, Cold War. These are narrative seeds, not finalized objectives. Secret integration should require earned reconciliation, evidence and credible organizational incentives, not a single arbitrary reputation threshold.

Earlier candidate mod identifiers (verify against current metadata): `com.samc137.aishi`, `com.samc137.isbspecialforces`. Detect capabilities and resources independently; do not assume a mod's presence guarantees a specific API, item or bot ID. Avoid duplicate spawn systems. Coordinate shared narrative with Sam C-137 where feasible.

## 7. Trader and economy

Provisional loyalty tiers: External Asset, Contracted Asset, Trusted Asset, Compartmentalized Asset. Use narrative unlocks in addition to or instead of conventional loyalty gates. USD and intelligence barters are candidate currencies. Inventory concepts: restricted platforms, ammunition, tactical equipment, optics, experimental medical items, encrypted storage, classified documents, facility access and special procurement.

Highest-end exclusive gear is reserved for ending B as requested; whether D grants distinct equivalent rewards is undecided. A and C should have meaningful consequences and rewards without invalidating B. Avoid making the most powerful ending the only rational choice. Optional Anarchy Flea compatibility could preserve rarity and banned-item economics through limited stock, quest gates and barters; not a core dependency.

## 8. Custom models and assets

The author has no prior 3D asset creation experience and intends to learn the workflow used by ISB-like mods. Research before choosing tools or asset formats. Inspect the actual ISB implementation and licenses; do not assume permission to reuse models, textures or bundles.

Proposed learning sequence:

1. Establish the exact Unity/editor and SPT client versions, bundle tooling, asset registration and licensing requirements.
2. Learn Blender fundamentals: meshes, transforms, UVs, normals, materials, texture baking and export.
3. Build one simple original static quest item as an end-to-end proof of concept, including icon, inventory registration, bundle loading and in-raid rendering.
4. Progress to equipment, attachment points, LODs, colliders and first/third-person presentation.
5. Research rigging, skinning, animation compatibility and clothing/armor integration before attempting complex wearable assets or character models.
6. Validate performance, dependencies, missing assets, packaging and distribution on clean SPT installations.

Maintain editable source assets separately from generated bundles. Track provenance, licenses, naming conventions and reproducible build steps. Avoid distributing proprietary game assets without authorization. All tools and pipeline steps above are proposed research targets, not verified SPT instructions.

## 9. Technical architecture (provisional)

Candidate C# server-side structure, subject to inspection of SPT 4.1.6 conventions and client-side requirements:

```text
BlackDivision.Directorate/
  Core/Trader/ Quests/ Assortment/ Items/ Progression/
  Campaigns/Directorate/ ShadowWar/
  Compatibility/Aishi/ ISBSpecialForces/ WTTBlackDivision/
  Services/StoryState/ Branching/ QuestRegistration/ CapabilityDetection/
  Database/locales/ quests/ items/ assort/
  Assets/Source/ Bundles/ Icons/
  Config/
  Tests/
  Docs/
```

Research vanilla story identifiers, state transitions, ending flags, quest condition types, event hooks, profile persistence, client UI constraints and load ordering. Prefer read-only observation of vanilla state and custom quest prerequisites; no edits to vanilla quest definitions or ending logic. If supported mechanisms cannot express a desired gate, report the limitation and propose alternatives for approval rather than silently patching vanilla.

Use stable IDs, isolated compatibility adapters, no mandatory external assembly references, deterministic registration, versioned custom progression and graceful degradation. Define explicit branch states, ending eligibility and mutually exclusive terminal outcomes. Make state transitions idempotent and testable. Preserve existing profiles and document install/uninstall limitations; never promise safe removal without tests.

## 10. Planning and approval workflow

Maintain living documentation: canonical evidence ledger, vanilla milestone map, narrative bible, quest specifications, branch graph, ending truth table, compatibility matrix, asset pipeline, technical decision records, test plan and approval register.

Each decision must be labeled Proposed, Research Required, Approved, Rejected or Superseded. Only the author can approve narrative or gameplay design. Review individual quests and dialogue at granular level before implementation. Technical prototypes may be separately approved without approving narrative content.

### Suggested development order

1. Research SPT and vanilla 1.0 narrative; inspect ISB/WTT source and permissions.
2. Establish project scaffolding and documentation; map vanilla milestones and ending constraints.
3. Define Black Division lore boundaries, character motivations and ending eligibility with author approval.
4. Build a minimal technical vertical slice: trader, one custom quest, one vanilla-state gate, one branch transition, persistence and a simple custom asset.
5. Approve campaign acts and individual quests; implement incrementally with tests.
6. Implement and validate standalone endings A/B/C.
7. Add optional integrations and secret ending D after core stability and narrative approval.
8. Expand custom gear, models and polish; test fresh and existing profiles across supported mod combinations.

### Open decisions

Exact vanilla ending mapping; how much canon is revealed and when; Janus's fate in each ending; documentary evidence authenticity; how D reconciles former adversaries; secret route prerequisites; whether custom endings occur before or after vanilla resolution; how post-ending encounters and assortments behave; rewards for A/C/D; level gates; client UI needs; model pipeline; licensing and collaboration with other mod authors.

**Do not implement the campaign from this document as if it were a finalized specification.**
