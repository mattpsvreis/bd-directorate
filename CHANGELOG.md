# Changelog

Versions follow `major.minor.patch`.

- **Major** — a break that existing profiles or an already published quest chain cannot absorb. Changing a quest id that players can already have saved, removing a shipped item template, or replacing the campaign runtime.
- **Minor** — a new quest or feature that does not invalidate what a previous release already saved.
- **Patch** — corrections and compatibility fixes that do not add a quest.

## 0.14.0

Act I finale achievements. Turning Beyond Obligation in grants Confidant. Turning A Question of Trust in grants Estrangement. The other is not granted.

- Both stay hidden until the turn-in. The achievement is the success reward of that quest.
- A profile that already finished the quest receives the achievement the next time the server loads.
- A later act finale uses the same shape.

## 0.13.0

Act I: Beyond Obligation, and Fence's A Question of Trust. Accepting Janus's task offers Fence's and gives an empty data storage device.

- The terminal is a reusable transfer. A config entry names the map, the zone, the action label, the duration, the item it consumes, and the item it creates. The hold has to finish. Stopping early leaves the original item alone.
- The filled device is the turn-in for both tasks. Completing one fails the other. Dying, or losing a device, does not.
- A lost empty device is replaced by Janus while Beyond Obligation is still accepted, and only when neither device is already held.
- The terminal is on Ground Zero. The duration and the rewards are not final.
- The transfer client is installed with Directorate, in `BepInEx/plugins/BD-Directorate`. The quest, the items, and the objective live in the transfer config. The marker only captures the zone.

## 0.12.0

Act I: A Way Out. It follows A Personal Matter.

- Four visit objectives on Shoreline: the pier terminal, the pier storage, Scav Island, and the coast by the railway bridge.
- No pickup, no extract, and no turn-in.
- It pays 12000 experience and 0.05 reputation.

## 0.11.1

Janus tasks after the prologue pay experience and 0.05 reputation. The amount of experience follows the work, from 5000 to 15000. A Small Favor pays 6000 experience, 0.02 Mechanic reputation, and 180000 roubles.

## 0.11.0

Act I: A Personal Matter. It follows Second Opinion.

- Accepting it offers Mechanic the task A Small Favor.
- A Small Favor is five hand-ins of ordinary items. Found in raid is not required.
- Janus's objective completes when A Small Favor is complete.

## 0.10.0

Act I: Second Opinion. It follows Radio Silence.

- Three visit objectives on The Laboratory: the containment area, the reported storage, and the reported destruction site.
- No pickup and no turn-in. The extract is required.
- All four objectives are shown when the task is accepted.

## 0.9.0

Act I: Radio Silence. It follows Information Asymmetry.

- Two visit objectives on Lighthouse, at the chalet.
- Quest-gated loose loot on Lighthouse, at the communications-equipment marker. The spawn exists only while the quest is accepted.
- The drive is turned in from the task list.
- Each objective after the first stays hidden until the one before it is done.

## 0.8.0

Act I: Information Asymmetry. It follows Loose Ends.

- One visit objective on Interchange, the office near IOWAH and IDEA.
- Quest-gated loose loot on Interchange, the transfer order in that office. The spawn exists only while the quest is accepted.
- The records are turned in from the task list. There is no plant location.
- The pickup, the extract, and the turn-in stay hidden until the objective before them is done.

## 0.7.0

Act I: Loose Ends. It follows Professional Courtesy.

- Two visit objectives on one map. The pickup and the extract stay hidden until the objective before them is done.
- Quest-gated loose loot on one map. The spawn exists only while the quest is accepted.
- Directorate Marker 0.4.0. Location is a dropdown of raid map ids.

## 0.6.1

Act I: Professional Courtesy.

- The task list shows the map name Interchange.
- The survive-and-extract check uses the same map name the server records.

## 0.6.0

Act I: Professional Courtesy. It follows Accounting for Losses.

- Quest-gated loose loot on one map. The spawn exists only while the quest is accepted.
- One visit objective and a survive-and-extract objective.

## 0.5.0

Act I: Accounting for Losses. It follows Missing Inventory.

- Six visit objectives across three maps.
- No pickup, plant, or extract requirement.

## 0.4.0

Act I: Missing Inventory. It follows Secure Line. Played on SPT 4.1.6.

- Quest-gated loose loot on one map, present only while the quest is accepted.
- WTT Content Backport is required for one quest-item mesh.

## 0.3.0

Prologue: Secure Line. Played on SPT 4.1.6.

- A quest item is placed only while the quest is accepted.

## 0.2.0

Prologue: Unsolicited Contact. Played on SPT 4.1.6 with WTT CommonLib 3.0.8.

- Janus unlocks at level 10. Loyalty stays at 1. He takes dollars and offers no stock and no services.
- Accepting the quest delivers his message as trader mail. The standard quest-mail window did not open for him.
- The task includes one hideout craft.

## 0.1.0

- Server mod for SPT 4.1. GUID `com.dark.bd.directorate`. Install folder `SPT_Runtime/user/mods/BD-Directorate`.
- Trader record and portrait.
- License is All Rights Reserved. See `LICENSE`.
