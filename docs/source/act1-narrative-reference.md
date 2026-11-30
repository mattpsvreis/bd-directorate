# Black Division: Directorate — Act I narrative reference

> **Status: Proposed / non-canonical**, except the two rows named here. Act I's display name is `Act I: New Acquaintances` (ACT-02). The first mission's display title is `Act I: Missing Inventory`, and its premise is approved (QST-05). Everything else in this file preserves the original brainstorming as a reference. It is not an implementation specification. Other titles, locations, objectives, dialogue, item definitions, rewards, dependencies and mechanics are provisional. Do not assign quest IDs or implement these proposals without approval. The approved `storyline-assort.md` and `docs/04-approval-register.md` remain authoritative. Acts II–VI and endings A–D are unchanged. "Mutual Interests" was the working act name and is not the display title.

## 1. Narrative foundations

The PMC wants a way out of Tarkov. Janus, a self-described high-ranking Black Division operative, has resources, intelligence and connections inaccessible to the PMC. The PMC offers something Janus increasingly values: an independent presence inside Tarkov, unaffiliated with his organization and capable of undertaking assignments on his behalf.

Janus initially wants to make use of the player, not recruit them. A relationship of convenience gradually becomes one of mutual dependence. Professional trust precedes personal trust. Janus's trust does not necessarily imply Black Division's trust.

Black Division's hierarchy, capabilities, objectives and relationship with TerraGroup should emerge slowly through environmental evidence, assignments and selective disclosures rather than exposition. By the end of Act I, the player should know more about Janus as an individual than about the organization itself.

## 2. Storyline structure

```text
PROLOGUE
  Unsolicited Contact (Approved; existing quest)
    └── Secure Line (Proposed)
         └── ACT I — New Acquaintances (Approved)
              01. Missing Inventory
              02. Accounting for Losses
              03. Professional Courtesy
              04. Loose Ends
              05. Information Asymmetry
              06. Radio Silence
              07. Second Opinion
              08. A Personal Matter
              09. A Way Out
              10. Beyond Obligation (first branching decision)
                   ├── Completed → ACT II A — Confidant
                   └── Failed / Refused → ACT II B — Estrangement
```

Neither branch necessarily determines the final ending. The first nine Act I quests are intended as a shared progression; quest ten is the first consequential branching decision.

Secure Line has since been approved. See `storyline-assort.md`. The tree above keeps the status it had when this outline was drafted.

## 3. Prologue

### Prologue I — Unsolicited Contact (Approved)

Existing quest ID: `674b10c0a1b2c3d4e5f60710`. See `storyline-assort.md` for the authoritative record.

The player finds an obsolete Black Division communications dossier in Labs, extracts with it, contacts Janus, constructs Intelligence Center level 1, crafts a Statement of Intent and plants it underneath the sofa in the same office. Janus is surprised by the contact; the channel was abandoned, not a recruitment test. He temporarily reinstates it, provides his callsign and identifies himself as a high-ranking operative. Contact is not trust.

### Prologue II — Secure Line (Proposed)

**Purpose:** Establish secure, persistent correspondence and transition into Act I. The radio protects operational security; it is not a gesture of personal trust.

**Prerequisite:** Complete Unsolicited Contact.

**Introduction — Janus (current working draft):**

> Our continued use of this frequency is not without risk. It was decommissioned for a reason, and I intend to keep it that way.
>
> I've arranged for a communications device to be left at the same location where you acquired our dossier. It operates on an encrypted frequency reserved for our correspondence.
>
> Retrieve it and return to your hideout. We will continue our conversation from there.
>
> This will be my last transmission on this frequency.

**Proposed objectives:** Locate the Black Division communications device on Labs; survive and extract with it.

**Proposed item:** Black Division Communications Device, special equipment, 1×2 slots.

> A compact, modified communications device operating on a proprietary encrypted channel. Its identifying markings have been deliberately removed. The device appears to have been preconfigured for communication with a single correspondent.

**Proposed implementation reference:** Spawn on the same desk as the original dossier (`laboratory`, `-266.907, 4.938, -374.339`), every raid until completion. Retain the device rather than consume it in a handover. It may eventually gate correspondence or services. No reputation reward or branching choice. Depends on Manimals' Labs office backport; without it, the proposed location is unavailable. Exact retention, loss/recovery and communication enforcement mechanics are unresolved.

The shipped quest is Prologue: Secure Line, `674b10c0a1b2c3d4e5f60712`. The item that shipped is the Modified COFDM Radio Communicator. It spawns on that desk only while the quest is accepted. Turn-in opens nothing. The dialogue and retention rules above were not what shipped. See `storyline-assort.md`.

**Original completion draft (superseded as preferred transition, retained for reference):**

> Good. I receive you clearly.
>
> From this point forward, all correspondence between us will take place through this device. Keep it in your possession and refrain from attempting to modify its configuration.
>
> Now that we have established a proper line of communication, perhaps we can discuss your circumstances in greater detail.

**Preferred completion / Act I transition:**

> Good. I receive you clearly.
>
> I've had some time to consider your statement. Your circumstances are unfortunate, although not particularly unique.
>
> There may be something I can do about them. However, I'm not in the business of extending favors to people I know virtually nothing about.
>
> Perhaps we can establish an arrangement. There are matters within Tarkov that require attention, and having someone independent of our organization could prove useful.
>
> You help me, I help you.
>
> We'll start with something simple.

Alternative titles originally considered: Frequency Shift, Going Dark, Closed Circuit, Channel Migration, Private Correspondence, Out of Band. Secure Line and Out of Band were preferred.

## 4. Act I — New Acquaintances

Themes: discretion, reciprocity, competence, independence, controlled disclosure and trust.

The first nine assignments establish a transactional relationship. The tenth asks for a genuine commitment beyond professional obligations. The player should have something meaningful to lose by helping Janus. The assignments should retrospectively form a coherent investigation rather than a series of unrelated errands.

### Stage I — Establishing competence

#### 01 — Missing Inventory

Approved as QST-05 and played in `0.4.0`. Quest id `674b10c0a1b2c3d4e5f60714`. The text, objectives, ledger item, Reserve desk, and +0.05 standing reward are in `storyline-assort.md`. The earlier title Proof of Concept is rejected.

The completion lines below are the original draft. They were not used.

> Everything appears to be in order. I appreciate someone who can follow instructions without introducing unnecessary complications.
>
> I think we can work with this.

#### 02 — Accounting for Losses

- Purpose: Establish reliability through investigation rather than combat.
- Original location: Woods, abandoned supply caches.
- Proposed objectives: Inspect multiple caches, document their condition and determine whether contents have been removed.
- Janus withholds what was originally stored there.
- Revelation: Someone has been interfering with Black Division's logistical infrastructure.

#### 03 — Professional Courtesy

- Purpose: Establish reciprocity and demonstrate that the arrangement is not one-sided.
- Original location: Woods or another suitable cache location.
- Proposed objectives: Locate an unclaimed supply cache and retrieve its contents; nothing needs to be returned to Janus.
- Proposed reward: Medical supplies, ammunition, equipment and provisions; potentially limited trader assortment.
- Revelation: Janus honors arrangements and is willing to commit resources to the relationship. Black Division maintains or knows of logistical infrastructure inside Tarkov.

> Before we proceed, I thought it appropriate to demonstrate that our arrangement extends beyond you doing things on my behalf.
>
> There is a cache of supplies that is no longer of use to us. I'll provide you with its location.
>
> Consider it a professional courtesy.

### Stage II — Establishing discretion

#### 04 — Loose Ends

- Purpose: Test discretion and expose the player to the aftermath of an unexplained operation.
- Original location: Streets of Tarkov, apartment of a missing TerraGroup employee.
- Proposed objectives: Locate the apartment, recover a concealed sealed package and extract.
- Environmental storytelling: Signs of a confrontation, overturned furniture, searched premises and missing occupants. Optional document identifies the occupant's TerraGroup connection; Janus does not mention it.
- Revelation: Black Division has an unexplained interest in TerraGroup personnel.
- Possible reward: Specialized equipment access.

> I imagine the circumstances surrounding your assignment have left you with some questions.
>
> In time, I may be in a position to answer them.
>
> For now, I would appreciate your discretion.

#### 05 — Information Asymmetry

- Purpose: Begin connecting earlier assignments.
- Original location: Interchange, commercial logistics offices.
- Proposed objectives: Retrieve shipping records whose entries correspond to equipment documented on Reserve, despite the facilities having no apparent connection.
- Revelation: Janus is conducting an investigation, not merely collecting intelligence.

#### 06 — Radio Silence

- Purpose: Introduce uncertainty within Janus's intelligence network.
- Original location: Shoreline, communications relay / weather station.
- Proposed objectives: Investigate a relay that stopped responding and determine whether its failure was accidental or deliberate.
- Revelation: Janus does not have complete visibility over his organization's activities. Someone may be withholding information.

### Stage III — Establishing personal trust

#### 07 — Second Opinion

- Purpose: Establish trust in the player's independent judgment.
- Original location: Lighthouse, several points of interest.
- Proposed objectives: Independently verify an intelligence report by surveying locations and documenting observations. Discover demonstrably false portions of the report.
- Combat is not the objective; Janus values information over a body count.
- Revelation: Janus is beginning to trust the PMC's observations over those of his own associates.
- Possible reward: Intelligence-related services.
- Incorporates the earlier six-quest concept titled Terms of Engagement.

> I've received several conflicting accounts of the situation in the area. Ordinarily, I wouldn't concern myself with such discrepancies, but the source of these reports makes them difficult to dismiss.
>
> I'd like an independent assessment.
>
> How you conduct yourself is entirely at your discretion. I need information, not a body count.

#### 08 — A Personal Matter

- Purpose: Establish personal trust through vulnerability.
- Original location: Unspecified abandoned military quarters or another suitable last-known location.
- Proposed objectives: Investigate the disappearance of a former associate, establish their fate, recover and return personal effects.
- Janus provides a name, description and last known location, but his information is incomplete. The original concept has the associate dead; the recovered belonging has no strategic value.
- Revelation: Janus has personal attachments, history and obligations independent of Black Division. He can act in a personal capacity.
- Possible reward: Preferential pricing.

> I see.
>
> I had suspected as much, although I had hoped to be mistaken.
>
> This was not an assignment sanctioned by my organization. I asked this of you in a personal capacity.
>
> You have my gratitude.

#### 09 — A Way Out

- Purpose: Demonstrate that Janus's offer is credible before asking for a deeper commitment.
- Original location: Terminal or infrastructure relevant to leaving Tarkov.
- Proposed objectives: Verify a piece of infrastructure that provides tangible evidence of a possible departure route.
- Revelation: Janus possesses the knowledge or access necessary to make escape possible, but cannot provide it immediately.
- Do not establish the precise escape mechanism yet.

### Stage IV — The first commitment

#### 10 — Beyond Obligation

- Purpose: First permanent narrative branching decision; distinguish professional cooperation from personal commitment.
- Original location: Labs or another location appropriate to the final evidence.
- Janus reveals that the earlier assignments were connected to a private investigation not fully disclosed to his organization.
- Inventory discrepancies, missing supplies, compromised premises, falsified intelligence and the failed relay become retrospectively meaningful.
- He needs a final piece of evidence. Recovering it would knowingly involve the player in an unauthorized operation with potential consequences for Janus and the PMC.
- He cannot guarantee compensation, protection or a favorable outcome. The player must have a meaningful reason to hesitate.
- The exact investigation, evidence, risks and competing interests are intentionally undefined.

**Introduction — original draft:**

> I believe I've been reasonably forthcoming with you throughout our correspondence. Not entirely, admittedly, but reasonably.
>
> The assignments you've undertaken on my behalf were not independent of one another. I've been looking into certain irregularities for some time, and your assistance has allowed me to make progress where I otherwise could not.
>
> There is one matter left to resolve.
>
> What I'm about to ask of you falls outside the scope of our existing arrangement. There are individuals within my organization who would take considerable issue with it.
>
> I won't pretend there is no risk involved, nor will I hold our previous arrangement over your head.
>
> You are under no obligation to assist me.
>
> But I would appreciate it if you did.

**Proposed branching outcomes:**

| Player action | Quest outcome | Janus's interpretation | Act II path |
| --- | --- | --- | --- |
| Recover and deliver evidence | Completed | Loyalty | A — Confidant |
| Explicitly decline | Failed | Unwillingness to commit | B — Estrangement |
| Accept and abandon | Failed | Unreliability | B — Estrangement |
| Permanently lose evidence | Failed | Negligence or incompetence | B — Estrangement |
| Deliver evidence to another party | Failed | Betrayal | B — Estrangement |

Record the reason for failure separately so future dialogue and animosity can differ without requiring five distinct storylines. Ordinary raid deaths should not permanently fail the quest. Permanent failure should follow a meaningful decision or clearly communicated consequence. How refusal, abandonment, irreversible loss and betrayal are implemented remains open; no alternate recipient has been selected.

**Success dialogue:**

> I had considered the possibility that you might walk away from this. I wouldn't have blamed you.
>
> Nevertheless, here we are.
>
> I think it's time I afforded you the same confidence you've afforded me.
>
> There are things about my organization, and about my presence here, that I believe you ought to know.

**Failure / refusal dialogue (generic baseline, to be differentiated):**

> I see.
>
> Perhaps I misjudged the nature of our arrangement. That is a mistake on my part.
>
> Our previous dealings remain unaffected, and I haven't forgotten what I owe you. However, I believe it would be prudent to reconsider the extent of our cooperation.
>
> I'll be in contact should anything relevant to your circumstances arise.

## 5. Act II — Diverging paths

### Path A — Confidant

Themes: trust, loyalty, complicity.

Janus increasingly treats the player as a trusted associate. The player gains privileged access to information, equipment and opportunities, learning about Black Division primarily through Janus's perspective. This creates dependence on his interpretation of events and potential complicity in his agenda. Personal trust does not guarantee organizational approval.

### Path B — Estrangement

Themes: distrust, independence, suspicion, potential animosity.

Janus becomes guarded, formal and strictly transactional again. He does not immediately become an antagonist. The regression should be noticeable after nine quests of growing familiarity. The player seeks alternative sources of information and may discover facts Janus would have preferred to conceal. Depending on the reason for failure and later choices, distrust may escalate into animosity.

### Branch design principles

Neither path should be objectively superior. Cooperation offers privileged access but a potentially biased perspective; refusal costs that relationship but enables independent discovery. Both paths could uncover the same event and reach different conclusions. Reconciliation, escalation, convergence and final endings remain undefined.

These two paths are a proposed relationship branch inside the campaign. They do not replace endings A–D.

## 6. Character and disclosure guardrails

By the end of Act I, the player should still not know Black Division's command structure, precise TerraGroup relationship, ultimate objectives in Tarkov, Janus's real identity or exact rank, or whether his interests fully align with his organization.

Janus should remain composed, precise and selectively forthcoming. His increasing familiarity should be reflected in his language and willingness to disclose information, not abrupt exposition or sentimentality.

Potential long-term thematic parallel: the PMC needs to escape Tarkov; Janus may need to escape an obligation, internal conflict, his past or Black Division itself. This is a thematic possibility, not established character history.

## 7. Proposed trader and narrative progression

| Milestone | Original proposed unlock |
| --- | --- |
| Prologue | Communications only |
| Missing Inventory (formerly Proof of Concept) | +0.05 standing. Shipped in QST-05. |
| Professional Courtesy | Limited supplies and provisions |
| Loose Ends | Specialized equipment |
| Second Opinion (formerly Terms of Engagement) | Intelligence-related services |
| A Personal Matter | Preferential pricing |
| Act I conclusion (formerly Common Ground) | Loyalty Level 2, subject to branch balancing |

Consider separating narrative trust from conventional trader reputation:

| Attribute | Purpose |
| --- | --- |
| Trader reputation | Commercial relationship and assortment |
| Professional trust | Confidence in competence and reliability |
| Personal trust | Willingness to disclose sensitive information |
| Animosity | Accumulated hostility resulting from decisions |
| Narrative flags | Specific decisions and failure reasons |

These need not be visible in the UI. A player may have excellent commercial reputation while being personally distrusted, or personal trust without access to restricted organizational resources. Whether to implement numerical attributes or simple flags is unresolved.

Loyalty 2's current gate is the placeholder in TRD-02: level 80, 15 reputation, and 100000 USD spent. The Act I conclusion row above does not change that.

## 8. Earlier six-quest reference

The ten-quest outline supersedes the earlier six-quest structure as the current working proposal, but its original concepts are retained here for comparison: Proof of Concept (retitled Missing Inventory) → Professional Courtesy → Loose Ends → Terms of Engagement → A Personal Matter → Common Ground. Terms of Engagement is incorporated into Second Opinion. Common Ground's mutual-commitment concept is incorporated into Beyond Obligation and its successful branch; it is not an additional quest.

**Original Common Ground completion draft (reference only):**

> When you first contacted me, I considered our correspondence a temporary inconvenience.
>
> Evidently, I was mistaken.
>
> You've proven yourself capable, resourceful and, perhaps more importantly, discreet. Those qualities are increasingly difficult to come by.
>
> I haven't forgotten why you contacted me. There is a way to get you out of Tarkov. I cannot offer it to you today, but I can put you in a position where it becomes possible.
>
> There are, however, matters of my own that require resolution.
>
> I believe our interests are sufficiently aligned to warrant a more permanent arrangement.

## 9. Open decisions and refinement workflow

- Missing Inventory is played in `0.4.0`. See `storyline-assort.md`.
- Establish the overarching investigation/conspiracy before finalizing individual assignments.
- Define what Janus wants, what Black Division wants, and where their interests diverge.
- Define the final evidence, meaningful cost of helping, and credible reasons to refuse.
- The Labs desk, the Labs sofa, and the Reserve ledger desk are the played points. Later outline locations still need a capture against the SPT environment, along with their item assets, quest triggers, extraction conditions, and mod dependencies.
- Refine quest titles, objectives, task cards, acceptance messages, completion/failure dialogue, rewards and assortment changes individually.
- Define radio persistence, loss and recovery behavior.
- Determine branch-specific commercial access and whether trust can be repaired.
- Define Act II and subsequent acts without prematurely committing to final endings.
- For each approved quest, record purpose, prerequisites, objectives, choices, opened/closed branches, rewards and missing-mod behavior in `storyline-assort.md`. Assign IDs only after approval.

## 10. Provenance

Original reference compiled from the approved Prologue I record in `storyline-assort.md` and the subsequent collaborative brainstorming of Prologue II, the initial six-quest Act I concept, and the revised ten-quest branching Act I concept. The ten-quest version is the latest working outline, not approved canon. No implementation changes are made by this document.
