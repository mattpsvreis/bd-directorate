# Act I capture

The two points are already measured. Values are in `docs/capture/act1-laboratory-zones.json`. This note is how they were taken, so the same tool can be used for the next spot.

## Result

Live values are in `storyline-assort.md`. The marker export in `docs/capture/` is the measurement session, including an earlier desk point that is not used.

The dossier export was labeled `placeitem` in the tool. It is the loose-loot point, not a second plant zone. The id spelling `bdd` is not a final item id.

The room comes from Manimals' 1.0 Labs office backport. That mod is a hard dependency for the campaign, not only these two points. Without it the coordinates do not match a room.

## How to capture another spot

Use Directorate Marker (`tools/Marker`), not the WTT zone nudging keys. Those keys did not move or select boxes on this install.

1. Restart the client after the marker DLL is built into `BepInEx/plugins/DirectorateMarker`.
2. Load Labs with the office backport installed.
3. In F12, open Directorate Marker. Set **Id**, **Kind** (`placeitem`, `visit`, `botzonekill`, `flarezone`, or `loot`), and **Location** (`laboratory`).
4. Aim at the surface and press **F9**. A box appears on that surface. Change **Place** if F9 is taken.
5. Adjust that box with **-1**, **-.1**, **-.01**, **+.01**, **+.1**, and **+1** on position, rotation, and scale. The selected box is green.
6. Press **Export**. The file is `BepInEx/plugins/DirectorateMarker/capture.json`.

WTT Client CommonLib can create and export zones, and its F12 fields are display-only. It is not the capture tool for this project.

## Missing Inventory ledger

The export is `docs/capture/act1-reserve-ledger.json`. The live point is in `storyline-assort.md`.

The marker's Location field says `reserve`. The server map id is `rezervbase`, and that is what the spawn hook checks. The scale in the export is the marker box. The item is placed at the position with rotation `0, 0, 0`.

The desk is in the locked room on the third floor of the black pawn, north side. The key named for it is RB-OB.
