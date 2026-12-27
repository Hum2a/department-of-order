# Art direction

Stylized cinematic 3D, brutalist concrete, muted slate, desaturated ochre, warm amber office lamps, restricted red accents, grey-blue rain. Original typography/signage and invented ministry logo (angular concentric square motif, not an existing political symbol). Strong silhouettes; authored composition before procedural detail. Wide street view framing the ministry tower, looming lobby, claustrophobic elevator, long archive corridors, cozy yet cold desks with CRT-like terminal UI. Use modular meshes (walls, frames, stairs, awnings, lamp posts) and trim texture palettes, then decals and grime. Keep gameplay contrast and legible signs; avoid generic asset-store appearance. NPC stylized geometric silhouettes with readable posture, not uncanny photorealism. Weather and light are atmosphere, not excessive effects. Original ambiences/score: ventilation drone, keyboard clicks, paper, rain on windows, unsettling sparse instrumental textures; no copied themes. Color-independent gameplay indicators, subtitles, optional reduced motion. Asset provenance must be documented in ART-LICENSES.md if any external asset enters the repository.

Visual review targets: 6 actual game screenshots (street, lobby, elevator, office, terminal, altered street) at 1080p; no fake screenshots as implementation evidence. Camera concrete focal length/FOV and composition tuned in Editor. Every scene should tell a story without dialogue.

## Interface: paperwork with a temper

From 0.8.0 every screen looks like a government file that has been slammed on the desk. The energy comes from comic-panel interfaces. Every shape, letter and mark is drawn in this project. Nothing is traced or copied from another game.

- **Two inks and one paper.** Black, stamp red and cream carry everything. Ochre and green appear only where red already has a meaning.
- **Cut, not drawn.** Panels are slabs with leaning ends. Documents have a torn lower edge and a hard shadow. The Ministry seal of concentric squares stands where another game would put a star.
- **Own lettering.** Titles, menus and speaker names use an original alphabet cut from straight pieces, in `UI/Lettering.cs`. Titles are pasted unevenly with some letters on red patches. Anything to be read at length stays in plain upright type.
- **Type stays legible.** Each line checks what it stands on and prints dark on paper or light on ink. Panels lean, sentences do not.
- **The chosen line** is red, pushed out of the stack, underlined by a second slab and marked with an arrow in place of its number. It never depends on colour alone.
- **Motion** is fast and stops dead: about a fifth of a second for a page, a tenth for a choice, half a second for the band that shouts a verdict. Input is never held up by it. Reduced motion draws everything at rest and drops the band.
- **High contrast** turns paper white, ink black and removes the printed dots.
