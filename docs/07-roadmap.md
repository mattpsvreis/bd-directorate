# Roadmap

The foundation is the document set, the approval register, and a server mod that loads without adding content. Everything below is later work and waits on the register.

1. Version spike for WTT CommonLib and, only if needed, Content Backport on SPT 4.1.6. Include the missing-quest-condition test (research items R1, R2, R5, R10).
2. Read the story pack's locales and quest conditions. Publish a milestone map with real ids. Do not invent ending flags. Review that map before any gate uses it (R3, R4).
3. Approve character, ending stakes, and act boundaries. No quest spec before that.
4. Write one quest spec at a time. Implement a quest only after its row is Approved.
5. First technical slice, after that approval: one trader, one quest, one gate that is safe when the story pack is missing, profile persistence, no custom mesh.
6. Standalone endings A, B, and C, each with its own rewards and an explicit terminal state.
7. Optional adapters for the story pack, WTT Black Division, ISB, and Lotus. Ending D only after core endings are stable and that route is approved.
8. Original items after the asset spike. Visits, rooms, and character models stay behind their own approval.

## This pass

| Item | State |
|---|---|
| Living docs, changelog, storyline assort, and register | In the repository root and `docs/` |
| Preliminary draft filed | `docs/source/preliminary-design.md` |
| Server skeleton | Builds, logs startup, registers no trader, quest, or item |
| Campaign content | Not started |
