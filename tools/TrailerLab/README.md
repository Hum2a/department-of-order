# TrailerLab

Edits the trailer from real play, using the game's own letters and faces.

1. Film: `tools\Veyr.ps1 Reel -Ffmpeg <ffmpeg.exe> -Scenes wheel,honours,loaf`
2. Cut: `node tools/TrailerLab/make.js <ffmpeg.exe> <footage folder> <title music .wav> <output folder> [stills:beat,beat]`

`plan.js` is the edit, counted in beats of the title tune (108 a minute). `stage.html` draws one frame at a time from that plan. Needs Node and Google Chrome. Film and footage stay out of the repository.
