# Directorate Marker

The client plugin installed with Directorate. It runs the campaign's terminal transfers, and it can capture boxes.

Open F12 and select **Directorate Marker**.

1. Set **Id**, **Kind**, and **Location**. Kind is `placeitem`, `visit`, `botzonekill`, `flarezone`, or `loot`. `loot` is a loose-item point. The others match the WTT quest-zone types. Location is a dropdown of raid map ids. Streets of Tarkov is `TarkovStreets`. Ground Zero is `Sandbox`, and `Sandbox_high` above level 20. A terminal transfer is captured as a normal zone. The quest, the items, and the objective are already set in the campaign.
2. Aim at the surface and press **F9**. A small box sits on that surface. The key is **Actions → Place** in F12 if F9 is taken. A zone the player has to stand in needs to be large enough to stand in.
3. Each position, rotation, and scale row has **-1**, **-.1**, **-.01**, **+.01**, **+.1**, and **+1**. The selected box is green and follows the numbers.
4. **Selected** switches boxes. **Delete selected** removes the green one.
5. **Export** writes every box to `BepInEx/plugins/DirectorateMarker/capture.json`, and the same file beside the plugin.

Leave the plugin installed. The transfers do not run without it.
