# D54 · The people who sign

These are acting choices drawn from the 107 cues in Lines, the 76 cards and ten visits in Docket, and the incidental dialogue in Phrases at db756ed. The last seven are paper studies only.

| Clerk or caller | What they want and what they hide | Cut selected from [the sheet](media/d54-cuts.svg) |
| --- | --- | --- |
| Irena Vale | She wants the next Director to owe her the chair and hides how hard she bit the pencil when Venn slipped out of the book. | B. A nib balanced on its point, from the swept crest through the underlined shoulders to the ink skirt. She can cross out a career by lifting one brow. |
| Oren Malk | He wants a witness on every carbon and hides that he still gets the second cup out. | C. A doubled question mark, spectacles first and feet last. A fan of triplicates escapes every time he gathers himself. |
| Director Sable | He wants the whole city to hear his egg is ready and hides that he keeps the screws for the next nameplate. | A. A little head in a scallop of honours so large it needs another person to clap for him. |
| Sera Ilk | She wants tomorrow's lead before five and hides that she has kept nine fingers clean in case it needs changing. | C. A visor and a composition stick form the two jaws of a sideways measuring tool. |
| Lio Quen | He wants seven uninterrupted minutes and hides the part of his lunch that made it into first class. | B. A running split tail with one heel perpetually missing the platform. |
| Pell Avra | He wants an address and hides the return tag of the only garment he owns. | A. The ring bites a crescent of daylight out of his low side and pulls the seams down with it. |
| Nima Voss | She wants the cooks seated at the table and hides the cost of a pension counted in spoons. | C. A squat kiln with a wide planted base and one raised ladle that can call the whole room to order. |
| Rusk Veil | He wants to be paid for what goes unwritten and hides the first red mark on his last innocent sheet. | B. The sharp corner of an unopened envelope, even the cap folded down flat. |
| Taro Esch | He wants a note that means home time and hides how often he checks a finished bridge by ear. | A. A low listening head between two great shoulders with a narrow fork sticking out like an aerial. |

The thirteen strokes of a signature are optional. The nervous pause before it is compulsory.

## The two people behind the counter

Vale's pen goes through her hair. The three citations on her lapel are for keeping the citations aligned. She checks her cuff, barely acknowledges you, indicates where to sign with one gloved finger and wipes the proposition away with the other hand. For the first time in her career, an alarm gets both elbows off the desk.

Malk signs his own receipt in triplicate. One copy has found its way round to his back. He peers down to check the copy, flinches when you arrive, offers the slip, then remembers the countersignature. Alarm pulls him back between his sleeves.

The telephone and counter use the same sculpt. The eyelids cut off the irises, the brows move independently, and the existing speech level drives width, teeth and jaw opening. Reduced motion keeps the speaking poses and removes the overshoot, idle business and breathing. Their old route speeds and planted ankles are unchanged.

## Shape and expression studies

These are **software renders of the authored geometry** under a simple light. Each portrait is shown at 240 × 288 in the original image. The standing studies show the rest pose at eight angles. The game adds perspective, the telephone backing, the scene lights, a planted stance and performance. Judge the final lighting from Unity captures separately.

[Both expression rows](media/d54-study-expressions.png) · [Vale turnaround](media/d54-study-vale.png) · [Malk turnaround](media/d54-study-malk.png)

## How to check this pair

Start at the existing scenes and use **Veyr → People → Rebuild Vale and Malk only**. This writes the two original prefab paths, their component meshes and the shared ink material and swatches. The editor checks the object, transform and Citizen IDs against the existing assets. Leave the scene generator alone.

In PlayMode, run `Veyr.Tests.CounterProof`. The first counter visit uses the lobby. The second uses Records. The test frames through the game camera, samples both arms at three speech beats and checks settling with reduced motion. Its input is a synthetic speech level. The telephone test uses Boot's live tube at native resolution, followed by the same models in a standing turn. The PNGs go to `Builds/D54`. The standalone Review route adds `02-malk` alongside `05-portrait`. Check that the spectacle rims clear the pupils, Vale's eyes stay lit under her fringe, fingers clear the desk, and the paper stack stays put.
