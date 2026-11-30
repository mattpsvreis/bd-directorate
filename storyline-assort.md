# Storyline assort

Branching record for Directorate. A collapsible may be filed as Proposed. Nothing in a Proposed entry is implemented, and it has no quest id until you approve it.

## How an entry is written

Inside each quest, record purpose, prerequisites, objectives, choices, which branches those choices open or close, rewards, and what happens if a required mod is missing.

## Tree

Missing Inventory is played in `0.4.0`. Later Act I quests stay Proposed and have no ids.

```text
Prologue
  Unsolicited Contact (Approved)
  Secure Line (Approved)
Act I — New Acquaintances
  Missing Inventory (Approved)
```

Extracting with the dossier unlocks Janus. Accepting the first quest is the contact. Planting the statement and turning it in is his reply. Secure Line is the radio. Completing it makes Act I: Missing Inventory available. The rest of the Act I outline is in `docs/source/act1-narrative-reference.md`.

## Quests

<details>
<summary>Prologue: Unsolicited Contact — <code>674b10c0a1b2c3d4e5f60710</code> — Approved</summary>

- Purpose: The player finds an obsolete Black Division channel and contacts Janus. The dossier does not explain hierarchy, purpose, capabilities, or the TerraGroup relationship. Janus is surprised. The channel was abandoned, not a recruitment test. Contact is not trust.
- Task card: the player's read of the file. It does not change after accept. Janus's letter arrives as a message on his special comms frequency. The vanilla quest-mail modal did not open for him. The turn-in window is his reply.
- Item: Black Division Communications Dossier. Unique quest item. Loose loot on the desk, not inside the PC tower and not a plant zone. Position `-266.907, 4.938, -374.339`, scale `0.45, 0.05, 0.25`, map `laboratory`. It spawns on every Labs raid until this quest is complete. It cannot be sold to traders or on the flea. The craft consumes it from the stash.
- Requires: level 10. Extracting with the dossier unlocks Janus. This gate is the server check, not a VisitAPI `startOnItems` hook.
- Special comms message on accept:

> Interesting.
>
> This channel was decommissioned some time ago. As far as I'm concerned, everyone with knowledge of its existence is either accounted for or dead.
>
> And yet, here you are.
>
> I don't know who you are, how you obtained these credentials, or what you intend to accomplish by contacting us. I would suggest you refrain from discussing any of that over this channel.
>
> Prepare a written statement. Your identity, affiliations, current circumstances, and your reasons for contacting us.
>
> Return to the office you likely acquired this channel's information from, and leave your statement underneath the sofa. Make sure it remains undisturbed.
>
> If it makes sense for us, we will get in contact with you.

- Objectives:
  - Construct Intelligence Center level 1.
  - Craft the Statement of Intent at Intelligence Center level 1. One printer paper and the dossier. 120 seconds. The craft consumes the dossier.
  - Plant the statement under the sofa. Zone `bd_directorate_quest1_place_statementofintent`, `placeitem`, position `-263.279, 4.285, -375.213`, scale `0.75`, map `laboratory`. Extracting after the plant is not required.
- Statement of Intent uses the base-game slim diary, is 1×1, and is a normal stash item. Its description says the player wants a way out of Tarkov. It counts whether or not it is found in raid.
- Choices: None. This quest does not pick an ending.
- Opens: Janus as a trader, with no assortment and no services. He unlocks when the dossier is extracted, before the quest is turned in.
- Closes: Nothing.
- Rewards: Trader unlock only. No reputation reward.
- Turn-in: Janus reinstates the channel as the line between him and the player, gives the callsign only, calls himself a high ranking operative of Black Division, and says he may be in contact again.
- Thumbnail: `res/questing/thumbnails/quest1/quest1.png`.
- If Manimals' Labs office backport is missing: the room is not there, so the item cannot be found and the plant cannot be completed.

</details>

<details>
<summary>Prologue: Secure Line — <code>674b10c0a1b2c3d4e5f60712</code> — Approved</summary>

- Purpose: A persistent channel. Not membership, recruitment, or trust. Nothing substantial about Black Division or its operations.
- Requires: Prologue: Unsolicited Contact completed.
- Item: Modified COFDM Radio Communicator, cloned from the Military COFDM Wireless Signal Transmitter. Not sellable, not tradable. Quest item. Same desk point as the dossier, and only while this quest is accepted.
- Objectives: locate it in The Laboratory's Manager's Office, found in raid. Survive and extract from The Laboratory.
- Turn-in is the success message in the locale. It makes Act I: Missing Inventory available. No reward, no assortment, no service.
- Thumbnail: `res/questing/thumbnails/quest2/quest2.png`.

</details>

<details>
<summary>Act I: Missing Inventory — <code>674b10c0a1b2c3d4e5f60714</code> — Approved</summary>

- Purpose: Janus asks for an inventory ledger from before the evacuation. The records look ordinary. He wants the discrepancies between what was recorded and what was delivered. The player may connect that he has military records from before Tarkov's collapse. That connection is not in the quest text, and it is not guaranteed.
- Requires: Prologue: Secure Line completed.
- Accept message and task description:

> Hello again. There is a matter I'd like you to look into.
>
> The military administrative office at the Reserve base should still contain records of equipment received and distributed prior to the evacuation. I'm particularly interested in an inventory ledger that was kept there.
>
> The records currently available to me are incomplete, and I'd like to establish whether certain discrepancies are merely administrative in nature.
>
> Locate the ledger and return it to our usual point of correspondence. Leave it underneath the sofa, as you did with your statement.

- Item: Munitions Inventory Ledger, `674b10c0a1b2c3d4e5f60704`. The short name is the same as the full name. Cloned from base item `6575a6ca8778e96ded05a802`. The mesh is WTT Content Backport's Rogue intel maps bundle, `item_barter_info_maps.bundle`. 2×1, 0.27 kg. Not sellable. Examined by default. Description: a ledger of munitions received and issued before the evacuation. It comes with locations to check: six supply caches across Customs, Woods, and Shoreline.
- Objectives:
  - Retrieve the Munitions Inventory Ledger from the military administrative office on Reserve. Found in raid. Loose loot on the desk, position `-163.974, 0.422, 34.387`, rotation `0, 0, 0`, map `rezervbase`. The marker export labeled the map `reserve`. It spawns only while this quest is accepted, the same rule as the radio. The desk is in the locked room on the third floor of the black pawn, north side. The key named for that room is RB-OB. Vanilla calls RB-OB the key to the eastern barracks duty officer's room.
  - Place the inventory ledger under the sofa in The Laboratory's Manager's Office. Same zone as the statement, `bd_directorate_quest1_place_statementofintent`. Twenty seconds, same as that plant.
- Choices: None.
- Opens: Nothing.
- Closes: Nothing.
- Rewards: +0.05 standing with Janus. No items, no money, no assortment.
- Turn-in:

> I've received the ledger.
>
> I appreciate your assistance. You'll find that I make a point of compensating those who make themselves useful to me.
>
> I'll be in contact soon.

- Thumbnail: `res/questing/thumbnails/quest3/quest3.png`.
- If the spawn point is wrong: the ledger is not on that desk. The plant can still be completed once the item is in the stash.
- If WTT Content Backport is missing: the ledger still exists, and its mesh bundle does not. The item has no map model in raid.
- If Manimals' Labs office backport is missing: the plant cannot be completed.

</details>
