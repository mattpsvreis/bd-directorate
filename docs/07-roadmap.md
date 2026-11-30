# Roadmap

`0.2.0` is the first playable quest. Everything below that quest waits on the register.

1. Version spike for WTT CommonLib and, only if needed, Content Backport on SPT 4.1.6. Include the missing-quest-condition test (research items R1, R2, R5, R10).
2. Read the story pack's locales and quest conditions. Publish a milestone map with real ids. Do not invent ending flags. Review that map before any gate uses it (R3, R4).
3. Approve character, ending stakes, and act boundaries. No quest spec before that.
4. Write one quest spec at a time. Implement a quest only after its row is Approved.
5. First technical slice: done in `0.2.0`. One trader, one quest, no custom mesh, playable with the story pack absent.
6. Standalone endings A, B, and C, each with its own rewards and an explicit terminal state.
7. Optional adapters for the story pack, ISB, and Lotus. WTT Black Division is a required install; using its bots or ids waits on its own approval. Ending D's concept is approved; implementation waits until core endings are stable and ISB's author has been coordinated with.
8. Original items after the asset spike. Visits, rooms, and character models stay behind their own approval.

## This pass

| Item | State |
|---|---|
| Living docs, changelog, storyline assort, and register | In the repository root and `docs/` |
| Preliminary draft filed | `docs/source/preliminary-design.md` |
| `0.2.0` | Janus, Unsolicited Contact, the dossier, the statement, the craft, and the plant. Played from accept through turn-in. |
