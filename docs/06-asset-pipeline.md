# Asset pipeline notes

Status: Research Required. No tools are installed by this foundation, and no sample mesh is included.

The author has not made 3D assets before. The first original asset, when approved, should be one simple static quest item: mesh, icon, database entry, bundle load, and a visible world model. Wearables, rigging, and characters come after that item works.

## What is known

- The storyline backport builds trader-room bundles with Unity 2022.3.43, which that readme identifies as the engine for EFT 0.16 and EFT 1.1. Source: `C:\Users\Dark\Desktop\SPT MODS\Storyline-Backport\README.md`.
- That pipeline uses AssetRipper and the game's own scenes, then puts original shaders back. Those steps extract Battlestate assets. They are not the path for Directorate's original items.
- WTT CommonLib documents item creation by cloning templates from JSON. Cloning an existing template does not create an original mesh. A new mesh still needs a bundle and an icon.
- VisitAPI item bundles are another client loading path. This project is not on VisitAPI. Do not assume a VisitAPI bundle layout applies to a WTT item.

## Rules already in force

- Keep editable source (`.blend`, textures, export settings) separate from generated bundles.
- Record provenance and license for every texture, model, and sound. Do not ship another mod's models or the game's models in this repository.
- Do not copy ISB or Black Division assets because those mods exist. Their licenses have not been checked item by item.
- Name files so a bundle can be rebuilt from the notes. The exact naming convention is still open.

## Not done

A reproducible command list for "Blender file to in-raid static item on SPT 4.1.6" does not exist yet. R9 in the research backlog is that task. Until it is filled in with a successful local build, this file stays a boundary note, not a tutorial.
