# Approval register

Only the author moves narrative or gameplay rows to Approved or Rejected. Update this table when that happens. Do not delete rejected rows.

| ID | Topic | Status | Current text |
|---|---|---|---|
| RT-01 | Campaign runtime | Approved | WTT CommonLib quest chains in the trader task list. Not VisitAPI rooms. Version not pinned. |
| RT-02 | Chapter presentation | Approved | Acts are ordered quest chains and icons. No retail STORY tab in the foundation. |
| RT-03 | VisitAPI dialogue later | Approved | Image or video backgrounds exist in VisitAPI and do not need custom rooms. Not in scope. |
| DEP-01 | Hard dependency set | Approved | WTT CommonLib after a 4.1.6 load test. WTT Black Division is a required install even before Directorate uses its bots or ids. Its 4.1.6 load is not verified, and there is no compile reference yet. Content Backport is required: the Munitions Inventory Ledger uses the Rogue intel maps bundle from `com.wtt.contentbackport` `~2.0.7`. It clones base item `6575a6ca8778e96ded05a802`, because the backport's own item id is not in the database yet when Directorate's items are created. |
| DEP-02 | Optional mods | Approved | Story pack, ISB Aishi, ISB Special Forces, Lotus. No compile references. |
| DEP-03 | Manimals Labs office | Approved | Hard dependency for the campaign, not only Act I. https://sp-mod.com/mod/2937/manimals-10-labs-office-backport Later quests are expected to keep using that room. Without it the campaign is not playable, including Unsolicited Contact. Not a compile reference. |
| CHR-01 | Callsign Janus | Approved | Janus is the callsign. The Unsolicited Contact turn-in may call him a high ranking operative of Black Division. A specific rank, identity, nationality, and title are undecided. Draft alternatives Overseer, Null, Handler, Warden, Cipher, Obsidian, Sable, and Meridian are rejected. |
| CHR-02 | Janus motives | Approved | Counterintelligence, recovery, and procurement. Loyalty ambiguous until an ending. Not approved dialogue. Premise: TerraGroup hired Black Division to contain the exposure and get TerraGroup out of it. The player can help Black Division finish that job, or stop them. How either result lands is not decided yet. Project premise, not a quoted canonical source. |
| END-A | Dismantlement | Approved | Player breaks Black Division as an organization. Janus's fate is not chosen. |
| END-B | Exoneration | Approved | Documentary protection, not declared moral innocence. Evidence may be genuine, selective, or manipulated. Not chosen. Highest-tier gear is a draft request, not a reward list. |
| END-C | Neutrality | Approved | Directorate's fate follows the vanilla outcome the player reached. Mapping does not exist yet. |
| END-D | ISB integration | Approved | Optional. Some operators follow Janus's side-switch, convinced by the player through quests alongside Aishi and Janus. Operators who stay with TerraGroup are abandoned and become remnants, as in Ending A. Reconciliation terms and coordination with ISB's author are still required before this is treated as compatible with that mod. |
| ACT-01 | Six-act outline | Approved | Act I's name is set in ACT-02. Acts II–VI keep the placeholder names Corporate Liability, Compartmentalization, Continuity Protocol, Conflict of Interest, and Executive Privilege. Order and level bands remain placeholders. Story milestones outrank level bands. The earlier Act I placeholder name Deniable Assets is superseded by ACT-02. |
| QST-ALL | Quest name backlog | Approved | Names in the preliminary draft, including the Shadow War list, stay unapproved. Keep them as references and propose them again when that part of the campaign is being written. |
| ACT-02 | Act I title | Approved | Display name `Act I: New Acquaintances`. Missions in this act display as `Act I: <mission title>`. |
| QST-05 | Missing Inventory | Approved | Display title `Act I: Missing Inventory`. Quest id `674b10c0a1b2c3d4e5f60714`. Follows Secure Line. Played through in `0.4.0`. Text, objectives, the ledger item, the Reserve desk, and the +0.05 standing reward are in `storyline-assort.md`. The earlier title Proof of Concept is rejected. |
| QST-00 | Unsolicited Contact | Approved | Display title `Prologue: Unsolicited Contact`. Text and objectives are in `storyline-assort.md`. The dossier unlocks Janus and is not an objective. No assortment. |
| QST-04 | Secure Line | Approved | Display title `Prologue: Secure Line`. Follows Unsolicited Contact. The radio spawns on the same desk only while this quest is accepted. It is not a membership, a recruitment, or trust. Turn-in opens nothing. |
| QST-01 | Proof of Intent | Superseded | Folded into Unsolicited Contact. No longer a separate quest. |
| QST-02 | Dossier kept in stash | Superseded | Earlier approval: the craft left the dossier in the stash. Replaced by QST-03. |
| QST-03 | Dossier consumed, spawn gated | Approved | The craft consumes the dossier from the stash. It still cannot be sold to traders or on the flea. It spawns in the Lab office on every raid until Unsolicited Contact is complete. The plant consumes the statement. |
| TRD-02 | Loyalty and currency | Approved | Dollars only. Starts at 0.00 reputation and loyalty 1. Loyalty 2 and above need level 80, 15 reputation, and 100000 USD spent. Placeholder until real tiers are decided. |
| TRD-01 | Unlock versus trust | Approved | Extracting with the dossier unlocks Janus so the quest can be accepted. Completing Unsolicited Contact does not open assortment or services. |
| RWD-01 | Loyalty tiers and currencies | Rejected | External through Compartmentalized Asset; USD and intelligence barters. Not a price list. |
| RWD-02 | Rewards for A, C, and D | Approved | Must matter, and must not make B the only sensible ending. Undecided. |
| GATE-01 | Vanilla milestone map | Approved | Do not invent ending flags. Build the map from story-pack locales and conditions, then review it. The map is not written yet. |
| AST-01 | Custom meshes | Approved | No asset work in the foundation. See `docs/06-asset-pipeline.md`. |
| LIC-01 | This project's license | Approved | All Rights Reserved for original work. Third-party notices live in `LICENSE`. |

Sample lines in the draft ("TerraGroup is a corporation…", "You are not Black Division…") are unapproved dialogue, not register entries.
