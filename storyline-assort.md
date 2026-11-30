# Storyline assort

Branching record for Directorate. A collapsible may be filed as Proposed. Nothing in a Proposed entry is implemented, and it has no quest id until you approve it.

## How an entry is written

Inside each quest, record purpose, prerequisites, objectives, choices, which branches those choices open or close, rewards, and what happens if a required mod is missing.

## Tree

Proposed only beyond this quest. No later quest ids have been assigned.

```text
Prologue
  Unsolicited Contact (Approved)
  Secure Line (Approved)
```

Extracting with the dossier unlocks Janus. Accepting the first quest is the contact. Planting the statement and turning it in is his reply. Secure Line is the radio. Later acts are not attached.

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
- Turn-in is the success message in the locale. It opens Act I later. No reward, no assortment, no service.
- Thumbnail: `res/questing/thumbnails/quest2/quest2.png`.

</details>
