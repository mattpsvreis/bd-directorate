# Directorate Marker

Client-only capture tool. It is not part of the campaign. There are no movement hotkeys.

Open F12 and select **Directorate Marker**.

1. Set **Id**, **Kind**, and **Location**. Kind is `placeitem`, `visit`, `botzonekill`, `flarezone`, or `loot`. `loot` is a loose-item point. The others match the WTT quest-zone types. Location is a dropdown of raid map ids. Streets of Tarkov is `TarkovStreets`.
2. Aim at the surface and press **F9**. A small box sits on that surface. The key is **Actions → Place** in F12 if F9 is taken.
3. Each position, rotation, and scale row has **-1**, **-.1**, **-.01**, **+.01**, **+.1**, and **+1**. The selected box is green and follows the numbers.
4. **Selected** switches boxes. **Delete selected** removes the green one.
5. **Export** writes every box to `BepInEx/plugins/DirectorateMarker/capture.json`.

Restart the game after the DLL is copied. Remove the `DirectorateMarker` plugin folder when you are finished capturing.
